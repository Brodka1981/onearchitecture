using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel.CONNECTIVITY.Egon;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Helpers.NV3;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Aruba.Workflow.WebApi.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using static System.Data.Entity.Migrations.Model.UpdateDatabaseOperation;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.Notifications.Model.DTO;
using Aruba.ServiceReferences;


namespace Aruba.Workflow.ArubaWF.DcServices.CloudDcs
{
    public class OpCloudDcsMigrationAccounts : OperationBase<List<String>, List<CloudDcsMigrationStatus>, NullWorkflowOperationValidator<List<String>>>
    {
        TECHNO_SERV_ModelInterface _technoServModelInterface;
        TECHNO_SERV_ReadModelInterface _tReadModel;
        TECHNO_CLOUD_ModelInterface _technoCloudModelInterface;
        TECHNO_CLOUD_ReadModelInterface _technoCloudReadModelInterface;
        CUST_ReadModelInterface _custReadModelInterface;
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OpCloudDcsMigrationAccounts(List<String> parameter) : base(parameter)
        {
            _tReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
            _technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            _technoCloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
            _technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            _custReadModelInterface = new CUST_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            var result = new List<CloudDcsMigrationStatus>();
            var companySettings = _technoCloudReadModelInterface.GetCloudCompaniesSettings();

            foreach (string login in Parameter)
            {
                CloudDcsMigrationStatus migration = null;
                try
                {
                    var loginInfo = _tReadModel.GetIdLoginAndIdAnagraficaFromLogin(login);

                    migration = _technoServModelInterface.GetOrCreateSDCloudMigration(loginInfo.IDLogin);

                    if (migration.MigratedLogin)
                    {
                        continue;
                    }

                    //La migrazione non è ancora stata completata, quindi proseguo:
                    if (migration.UserType == null)
                    {
                        //STEP 1: Definisco lo UserType se non ancora presente:
                        ReadModel.CloudDcsHybridUserT0 cloudDcsUtentiIbridiT0 = _tReadModel.GetCloudDcsHybridUserFromT0(login);
                        ReadModel.CloudComputing cloudComputing = _technoCloudReadModelInterface.GetCloudComputingByIdLogin(migration.IdLogin).FirstOrDefault();

                        if (cloudDcsUtentiIbridiT0 != null)
                        {
                            migration.CompanyId = cloudDcsUtentiIbridiT0.CompanyId;

                            
                            if (companySettings.Any(x => x.CompanyID == migration.CompanyId)) 
                            {
                                migration.UserType = DTO.Enums.CloudDcsMigrationUserType.Ibrido;
                            }
                            else
                            {
                                migration.UserType = DTO.Enums.CloudDcsMigrationUserType.Reseller; //ibrido reseller
                            }
                        }
                        else if (cloudComputing != null)
                        {
                            migration.CompanyId = cloudComputing.CompanyID;

                            if (companySettings.Any(x => x.CompanyID == migration.CompanyId))
                            {
                                migration.UserType = DTO.Enums.CloudDcsMigrationUserType.Standard;
                            }
                            else
                            {
                                migration.UserType = DTO.Enums.CloudDcsMigrationUserType.Reseller;
                            }
                        }
                        else
                        {
                            migration.CompanyId = 1;
                            migration.UserType = DTO.Enums.CloudDcsMigrationUserType.Standard;
                        }
                    }

                    if (migration.UserType == DTO.Enums.CloudDcsMigrationUserType.Ibrido)
                    {
                        if (migration.NewIdLogin == null)
                        {
                            //creo nuova login clone oldLogin > stessa IdAnagrafica
                            int? newIdLogin = CreateArubaLogin(loginInfo.IDAnagrafica);

                            if(newIdLogin == null)
                            {
                                throw new Exception("Unable to create new Aruba Login");
                            }

                            migration.NewIdLogin = newIdLogin;
                        }

                        if (!migration.ChangedCloudOwnership)
                        {
                            //modifico IdLogin nella cloudComputing
                            ChangeCloudOwnership(migration.IdLogin, migration.NewIdLogin.Value);
                            migration.ChangedCloudOwnership = true;
                        }
                    }

                    var cloudServices = GetAndDeleteNotExpiredCloudServicesToMigrate(migration.IdLogin);

                    if (string.IsNullOrEmpty(migration.CloudUsername))
                    {
                        migration.CloudUsername = AddCloudUser(migration.IdLogin, migration.CompanyId, cloudServices);
                    }

                    if (!migration.AddedCloudResources && cloudServices.Any())
                    {
                        //associa eventuali CB al nuovo utente e ne imposta la data di rinnovo
                        AddCloudServices(migration.CloudUsername, cloudServices);
                        migration.AddedCloudResources = true;
                    }

                    if (!migration.DeactivatedSDServices && cloudServices.Any())
                    {
                        DisableServices(migration.IdLogin, cloudServices);
                        migration.DeactivatedSDServices = true;
                    }

                    if(migration.ChangedCloudOwnership && !migration.UpdatedPayments)
                    {
                        List<CloudDcsCBADevicesMatch> matches = new List<CloudDcsCBADevicesMatch>();
                        var newLoginInfo = _tReadModel.GetLoginNameByLoginIds(new List<int> { migration.NewIdLogin.Value }).FirstOrDefault();

                        if (newLoginInfo != null)
                        {
                            matches = DuplicatePayments(login, newLoginInfo.Login);
                        }
                        else
                        {
                            throw new Exception("Unable to find new login on database");
                        }

                        if (matches.Any())
                        {
                            UpdateAutoRecharge(migration.NewIdLogin.Value, matches);
                        }

                        migration.UpdatedPayments = true;
                    }

                    _technoServModelInterface.UpdateServicesWithCloudDcsUsername(migration.IdLogin, migration.CloudUsername);


                    if (migration.UserType == DTO.Enums.CloudDcsMigrationUserType.Reseller)
                    {
                        //  cerco utente nuovo appena creato in CloudComputing
                        var findIDLogin = _tReadModel.GetIdLoginFromCloudComputingUsername(migration.CloudUsername);

                        if (!findIDLogin.HasValue && !migration.DisabledAutorenew)
                        {
                            //  Se non esiste, disabilito tutti gli autorinnovi
                            var autorenewServices = _tReadModel.GetAutorenewEnabledServices(migration.IdLogin);
                            if(autorenewServices.Any())
                            {
                                //disabling Autorenew:
                                var wfPar = new SetMyDatacenterAutoRenewParameter
                                {
                                    Modules = autorenewServices.Select(x => new MyDatacenterAutoRenewModule
                                    {
                                        ModuleID = x.ServiceId,
                                        ModuleType = (MyDatacenterAutoRenewModuleType)x.ServiceType,
                                        FrequencyDuration = x.AutoRenewFrequency
                                    }).ToList(),

                                    DeviceId = null,
                                    DeviceType = null,
                                    EnableAutoRenew = false
                                };

                                var wfResponse = ExecuteWorkflow("Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFSetMyDatacenterAutoRenew", wfPar, false);

                                if (wfResponse != null && !wfResponse.Success)
                                {
                                    throw new Exception("Failed while trying to disable autornew");
                                }

                                migration.DisabledAutorenew = true;
                            }
                        }
                    }

                    migration.MigratedLogin = true;

                }
                catch (Exception ex)
                {
                    //UPDATE SDCloudMigrations --> LastError
                    migration.LastError =$"{ex.Message}\r\n{ex.StackTrace}";
                }
                finally
                {
                    _technoServModelInterface.UpdateSDCloudMigrationStatus(migration);
                    result.Add(migration);
                }
            }

            Result = result;
        }

        public override void Reverse()
        {

        }

        private List<CloudService> GetAndDeleteNotExpiredCloudServicesToMigrate(int idLogin)
        {
            List<CloudService> result = new List<CloudService>();

            var cloudServices = _tReadModel.GetCloudServicesToMigrate(idLogin);

            foreach (var service in cloudServices)
            {
                if (service.ServiceType == "CloudBackup" && service.NewExpiryDate.AddDays(17) < DateTime.Now)
                {
                    if(service.ArticleID > 0)
                    {
                        //deprovisiono il servizio.
                        var cloudBackupService = Aruba.ServiceReferences.ServiceManager.GetWsBackupService();

                        var deprovisioningResult = cloudBackupService.SetBackupAccountStatusAsDeleted(service.CloudID);
                        if (deprovisioningResult.Success)
                        {
                            _technoServModelInterface.DeleteMyDatacenterCloudBackup(service.ServiceID, service.ArticleID);
                        }
                        else
                        {
                            //throw error
                            throw new Exception(string.Format("SetBackupAccountStatusAsDeleted Fails and Return Code:{0} - Message:{1} - Error:{2}", 
                                deprovisioningResult.ResultCode, 
                                deprovisioningResult.ResultMessage, 
                                deprovisioningResult.ExceptionInfo != null ? deprovisioningResult.ExceptionInfo._fullString : ""));
                        }
                    }
                    else
                    {
                        throw new Exception($"Cannot delete CloudBackup older than 17 days: {service.ServiceID}. Article ID not found.");
                    }
                }
                else if(service.ServiceType == "CloudServer.OpenStackPro" && service.NewExpiryDate.AddDays(17) < DateTime.Now)
                {
                    throw new Exception($"Cannot proceed because there's a VDS to be deprovisioned: ServiceID: {service.ServiceID} - CloudID: {service.CloudID}");
                }
                else
                {
                    var serviceToMigrate = new CloudService()
                    {
                        DataCenterID = service.DataCenterID,
                        NewExpiryDate = service.NewExpiryDate,
                        ServiceID = service.CloudID.ToString(),
                        ServiceType = service.ServiceType,
                    };

                    result.Add(serviceToMigrate);
                }
            }

            return result;
        }

        private int? CreateArubaLogin(int idAnagrafica)
        {
            int? result = null;
            string companyCode = "ARUBA";

            CreateLogin loginData = new CreateLogin
            {
                UserName = null,
                CompanyCode = companyCode,
                Password = null,
                IDAnagrafica = idAnagrafica,
                ClientIP = ClientIP, //oppure 127.0.0.1?
                CustomerCode = null,
                GeneratePassword = true,
                SkipNotification = true,
            };
            var response = ExecuteWorkflow("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFCustomer.WFCreateLogin", loginData, false);

            if (response.Success)
            {
                var newLoginValues = response.GetResultValue<CreatedLogin>();
                if(newLoginValues != null)
                {
                    result = newLoginValues.IdLogin;
                }
            }

            return result;
        }

        private void DisableServices(int loginId, List<CloudService> services)
        {
            if(services.Any(x => x.ServiceType == "CloudBackup"))
            {
                _technoServModelInterface.DisableMigratedServices(loginId, DTO.Enums.MyDatacenterModuleType.CloudBackup);
            }

            if (services.Any(x => x.ServiceType == "CloudServer.OpenStackPro"))
            {
                _technoServModelInterface.DisableMigratedServices(loginId, DTO.Enums.MyDatacenterModuleType.Server);
            }
        }

        private void UpdateAutoRecharge(int newIDLogin, List<CloudDcsCBADevicesMatch> devicePairs)
        {
            ReadModel.CloudComputing cloudComputing = _technoCloudReadModelInterface.GetCloudComputingByIdLogin(newIDLogin).FirstOrDefault(x => x.ServiceState == ReadModel.Enums.CloudServiceState.Active);

            if (cloudComputing != null)
            {
                CloudDcsPaymentDevice currentPayment = _tReadModel.GetCurrentAutoRechargeDeviceID(cloudComputing.IDCloudComputing);
                if (currentPayment != null)
                {
                    var newPaymentDevice = devicePairs.Where(x => x.OldDeviceId == currentPayment.DeviceID && x.DeviceType == currentPayment.DeviceType).FirstOrDefault();

                    if (newPaymentDevice != null)
                    {
                        //_technoServModelInterface.UpdateAutoRechargeDevice(cloudComputing.IDCloudComputing, newPaymentDevice.NewDeviceId);
                        var parameters = new SetCloudAutoRechargeParameter()
                        {
                            CloudComputingId = cloudComputing.IDCloudComputing,
                            DeviceId = newPaymentDevice.NewDeviceId,
                            DeviceType = (DTO.Enums.DeviceType)newPaymentDevice.DeviceType,
                            EnableAutoRecharge = true
                        };

                        var result = ExecuteWorkflow("Aruba.Workflow.Cloud", "Aruba.Workflow.Cloud.WFSetCloudAutoRecharge", parameters, false);

                        if (!result.Success)
                        {
                            var inputData = JsonConvert.SerializeObject(parameters);
                            throw new Exception($"WFSetCloudAutoRecharge failed. \r\n Data: {parameters}");
                        }
                    }
                    else
                    {
                        throw new Exception("Cannot find the corrisponding new device from CBA Response");
                    }
                }

            }
            else
            {
                throw new Exception("Cannot found cloud computing active account");
            }
        }

        private List<CloudDcsCBADevicesMatch> DuplicatePayments(string oldLogin, string newLogin)
        {
            List<CloudDcsCBADevicesMatch> result = new List<CloudDcsCBADevicesMatch>();

            var cbaService = ServiceManager.Get_CBA_ServiceClient();

            if (cbaService != null)
            {
                var cbaProviders = new List<Aruba.ServiceReferences.CBA_ServiceReference.Provider> {
                                    ServiceReferences.CBA_ServiceReference.Provider.SELLA,
                                    ServiceReferences.CBA_ServiceReference.Provider.FABRICK,
                                    ServiceReferences.CBA_ServiceReference.Provider.PAYPAL,
                                    ServiceReferences.CBA_ServiceReference.Provider.INGENICO
                };

                var cbaRequest = new ServiceReferences.CBA_ServiceReference.CloneDeviceByAccount_Request()
                {
                    Company_ID = 1,
                    SourceAccount = new ServiceReferences.CBA_ServiceReference.CloneDeviceAccount_Request() { UserType_ID = 0, User_Login = oldLogin },
                    TargetAccount = new ServiceReferences.CBA_ServiceReference.CloneDeviceAccount_Request() { UserType_ID = 0, User_Login = newLogin },
                    ProvidersToClone = cbaProviders.ToArray(),
                    Correlation_ID = Guid.NewGuid()
                };
                var cbaResult = cbaService.CloneDeviceByAccount(cbaRequest);
                if (cbaResult != null && cbaResult.Result_Data?.Success == true)
                {
                    var clonedDevices = cbaResult.CloneDevice.ToList();

                    result = clonedDevices.Select(x => new CloudDcsCBADevicesMatch()
                    {
                        NewDeviceId = x.TargetDeviceID,
                        OldDeviceId = x.SourceDeviceID,
                        DeviceType = (ReadModel.Enums.DeviceType)x.Provider,
                    }).ToList();
                }
                else if (cbaResult.Result_Data?.Code != 2012 && cbaResult.Result_Data?.Code != 2013) 
                {
                    //Error Code: 2012 means no login found, 2013 means login not enabled.
                    //If so, there are no devices to be cloned (not entering this code block). Otherwise I log the error:
                    string sentData = JsonConvert.SerializeObject(cbaRequest);
                    string errorReceived = cbaResult?.Result_Data?.Message;
                    int? errorCode = cbaResult?.Result_Data?.Code;
                    throw new Exception($"Error while calling CBA Service CloneDeviceByAccount.\r\n Error { errorCode }: { errorReceived } \r\n Request: { sentData }");
                }
            }
            else
            {
                throw new Exception("Cannot initialize CBA Service");
            }

            return result;
        }

        #region calls to CLOUD WS

        private void ChangeCloudOwnership(int IdLogin, int NewIdLogin)
        {
            var parameters = new ChangeCloudOwnershipRequest() { IDLogin = IdLogin, NewIDLogin = NewIdLogin };
            var result = ExecuteWorkflow("Aruba.Workflow.Cloud", "Aruba.Workflow.Cloud.WFChangeCloudOwnership", parameters, false);
            if (!result.Success)
            {
                throw new Exception(result.Error.Message);
            }
            return;
        }

        private string AddCloudUser(int IdLogin, int? CompanyId, List<CloudService> services)
        {
            var parameters = new AddCloudUserRequest() { IDLogin = IdLogin, CompanyID = CompanyId, CloudServices = services };
            var result = ExecuteWorkflow("Aruba.Workflow.Cloud", "Aruba.Workflow.Cloud.WFAddCloudUser", parameters, false);
            if (!result.Success)
            {
                throw new Exception(result.Error.Message);
            }
            var res = result.GetResultValue<ReadModel.AddCloudUserResult>();

            if (string.IsNullOrEmpty(res.Username))
            {
                //cercare l'IDLogin nella tab CloudComputing?
                throw new Exception("WFAddCloudUser completed, but no Username was returned");
            }

            return res.Username;
        }

        private void AddCloudServices(string cloudUsername, List<CloudService> services)
        {
            var parameters = new AddCloudServicesRequest() { CloudServices = services, UserName = cloudUsername };
            var test = JsonConvert.SerializeObject(parameters);
            var result = ExecuteWorkflow("Aruba.Workflow.Cloud", "Aruba.Workflow.Cloud.WFAddCloudServices", parameters, false);
            if (!result.Success)
            {
                if (result.ResultSystemMessage.Contains("Can not find User in DB"))
                {
                    //riprovo una volta
                    System.Threading.Thread.Sleep(1000);
                    result = ExecuteWorkflow("Aruba.Workflow.Cloud", "Aruba.Workflow.Cloud.WFAddCloudServices", parameters, false);

                    if (!result.Success)
                    {
                        throw new Exception($"{result.Error.Message}\r\n{result.ResultSystemMessage} --- Ritentare posizione.");
                    }
                }
                else
                {
                    throw new Exception($"{result.Error.Message}\r\n{result.ResultSystemMessage}");
                }
            }

            return;
        }

        #endregion

    }
}

