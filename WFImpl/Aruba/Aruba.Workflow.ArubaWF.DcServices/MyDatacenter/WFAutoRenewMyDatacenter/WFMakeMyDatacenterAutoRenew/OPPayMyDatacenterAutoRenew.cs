using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel.AUTH;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Aruba.Workflow.ArubaWF.Common;
using Aruba.Workflow.ArubaWF.DcServices.Common;
using Aruba.Workflow.Services.Payment;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPPayMyDatacenterAutoRenew : OperationBase<DTO.PayMyDatacenterAutoRenewParameter, ReadModel.MakeMyDatacenterAutoRenewResult, NullWorkflowOperationValidator<DTO.PayMyDatacenterAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;
        private readonly TECHNO_SERV_ModelInterface _technorailModelInterface;

        ReadModel.LoginInfo loginInfo;
        Services.AutoRenew.AutoRenewServiceHelper autoRenewService;
        DTO.TECHNORAIL.ServizioAddebitoAutomatico saa;

        private DbContextTransaction _technorailTransaction;

        public OPPayMyDatacenterAutoRenew(DTO.PayMyDatacenterAutoRenewParameter parameter) : base(parameter)
        {
            this._technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            this._technorailModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            //aa add to handle the transaction
            ArubaTechnorailDAL dalTechnorail = new ArubaTechnorailDAL();
            _technorailTransaction = dalTechnorail.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        public override void Run()
        {
            try
            {

                Result = new ReadModel.MakeMyDatacenterAutoRenewResult()
                {
                    OrderId = Parameter.OrderId
                };

                var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                var technoCloucReadInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                
                var cbaService = new CbaServiceHelper();
                autoRenewService = new Services.AutoRenew.AutoRenewServiceHelper();

                var addebitiServiceType = AutoRenewUtilities.GetAddebitiServiceType(Parameter.ModuleType);

                //Get senority of customer
                int? daysOfSeniority = null;
                loginInfo = technoCustReadModelInterface.GetLoginByLoginId(Parameter.LoginId);

                if (loginInfo == null)
                {
                    throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_DCSERVICE_AUTORENEW_USER_NOT_FOUND.AddPar(Parameter.LoginId));
                }

                daysOfSeniority = technoCustReadModelInterface.GetUserDaysOfSeniority(loginInfo.Login);

                //Check if service's owner is a Reseller's Customer user  
                if (!string.IsNullOrEmpty(Parameter.CloudDcsUsername))
                {
                    var cloudComputing = technoCloucReadInterface.GetClodComputingByUserName(Parameter.CloudDcsUsername);
                    UserContext = new Interfaces.Common.UserContext
                    {
                        Provider = cloudComputing != null ? AuthProviders.AuthProvider_Cloud : AuthProviders.AuthProvider_Cloud_Reseller_Customer,
                        ProviderLogin = Parameter.CloudDcsUsername
                    };
                }


                saa = _technorailReadModelInterface.GetServizioAddebitoAutomatico((int)addebitiServiceType, Parameter.ModuleId);
                if (saa == null)
                {
                    throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_DCSERVICE_AUTORENEW_DISABLED_OR_NOT_EXISTS.AddPar(Parameter.ModuleId));
                }

                //Insert order on ServiziAddebitiAutomaticiOrdini
                _technorailModelInterface.SaveAutomaticRenewalOrderId(Parameter.OrderId, saa.IDServizioAddebitoAutomatico);

                if (saa.Blocked)
                {
                    string messageLog = "Servizio di autorinnovo bloccato";
                    LogError("Get del servizio di addebito", messageLog);
                    throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_DCSERVICE_AUTORENEW_BLOCKED.AddPar(Parameter.ModuleId));
                }

                //Check ang get order payment details
                var orderTotal = technoCommReadModelInterface.GetOrderTotal(Parameter.OrderId.ToString());
                if (!orderTotal.PaymentId.HasValue)
                {
                    var item = new ReadModel.ServiceAutoRenewItem()
                    {
                        CompanyId = saa.Company,
                        DeviceID = saa.DeviceID,
                        DeviceType = saa.DeviceType,
                        IDAnagrafica = Parameter.CustomerId,
                        Duration = 0,
                        IDCollegamento = Parameter.ModuleId,
                        IDOrdine = Parameter.OrderId,
                        IDService = Parameter.ModuleId,
                        TotalGrossAmount = orderTotal.TotalWithVat,
                        TotalNetAmount = orderTotal.TotalWithoutVat, 
                        Login = loginInfo.Login,
                        ProductType = saa.ProductType,
                        ServiceType = saa.ServiceType, 
                        //RetryUntilDate = DateTime.Now.AddHours(3), removed default 00:00
                        CustomerInfo = UserContext?.Provider == AuthProviders.AuthProvider_Cloud_Reseller_Customer ? null : custReadModelInterface.GetCustomer(loginInfo.Login, orderTotal.CustomerId.ToString()),
                        DaysOfSeniority = daysOfSeniority,
                        //CustomInfo = new string[] { "notify_order_paid_disabled" } //We need it to block the send payment confirmation email by the framework
                    };

                    try
                    {
                        cbaService.Validate(item, UserContext);
                    }
                    catch (CBAException ex)
                    {
                        LogError("Validazione pagamento CBA", "Fallita la validazione CBA");
                        throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_DCSERVICE_AUTORENEW_VALIDATION_CBA_FAILED.AddPar(item.IDOrdine, item.IDCollegamento, ex));
                    }

                    //Enqueue CBA auto payment
                    cbaService.EnqueueAutopay(item, UserContext);
                    string messageLog = string.Format("Ordine di autorinnovo {0} creato e pagamento accodato correttamente", Parameter.OrderId);
                    LogInfo("Accodamento pagamento", messageLog);
                    AutoRenewUtilities.SetTicket(saa, AutoRenewUtilities.TicketStatus.AutoRenewSuccess, messageLog, Parameter.NextRenewDate);
                    _technorailTransaction.Commit();
                    _technorailTransaction.Dispose();
                }
                else
                {
                    Result.OrderJustPaid = true;
                }

            }
            catch (WorkflowOperationException)
            {
                SendFailureMail();
                throw;
            }
            catch (Exception ex)
            {
                string errorMessage = string.Format("Errore generico {0}", ex.Message);
                //AutoRenewUtilities.SetTicket(saa, AutoRenewUtilities.TicketStatus.AutoRenewFailed, errorMessage, DateTime.Now.AddDays(1));
                LogError("Errore generico", errorMessage);
                SendFailureMail();
                throw new WorkflowOperationException(MessageCodesDedicatedServer.ERR_DCSERVICE_AUTORENEW_GENERIC_ERROR.AddPar(Parameter.ModuleType, Parameter.ModuleId, WFUtils.GetAllExcMessage(ex)));
            }
        }


        private void SendFailureMail()
        {
            var technoReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            string serverName = string.Empty;

            switch (Parameter.ModuleType)
            {
                case MyDatacenterAutoRenewModuleType.Housing:
                    var housingInfo = technoReadModelInterface.GetHousingDetails(Parameter.ModuleId);
                    serverName = housingInfo?.Name ?? "";
                    break;
                case MyDatacenterAutoRenewModuleType.DedicatedServer:
                    var dedicatedServerInfo = technoReadModelInterface.GetDedicatedServerDetails(Parameter.ModuleId);
                    serverName = dedicatedServerInfo?.Name ?? "";
                    break;
                case MyDatacenterAutoRenewModuleType.Switch:
                    var dedicatedServerSwitchInfo = technoReadModelInterface.GetDedicatedServerSwitchDetails(Parameter.ModuleId);
                    serverName = dedicatedServerSwitchInfo?.Name ?? "";
                    break;
                case MyDatacenterAutoRenewModuleType.Firewall:
                    var dedicatedServerFirewallInfo = technoReadModelInterface.GetDedicatedServerFirewallDetails(Parameter.ModuleId);
                    serverName = dedicatedServerFirewallInfo?.Name ?? "";
                    break;
                case MyDatacenterAutoRenewModuleType.CloudBackup:
                    var dedicatedServerCloudBackupInfo = technoReadModelInterface.GetDedicatedServerCloudBackupDetails(Parameter.ModuleId);
                    serverName = dedicatedServerCloudBackupInfo?.Name ?? "";
                    break;
                case MyDatacenterAutoRenewModuleType.BoxStorage:
                    var dedicatedBoxStorageBackupInfo = technoReadModelInterface.GetDedicatedServerBoxStorageDetails(Parameter.ModuleId);
                    serverName = dedicatedBoxStorageBackupInfo?.Name ?? "";
                    break;
            }


            var par = new DTO.SendMailForMyDatacenterAutoRenewParameter();
            par.NotificationType = NotificationType.DcService_AutoRenew_Make_KO;
            par.UserName = loginInfo != null ? loginInfo.Login : UserContext.UserName;
            par.ServiceId = Parameter.ModuleId;
            par.MyDcRenewType = Parameter.ModuleType;
            par.CustomerID = Parameter.CustomerId;
            par.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
            {
                new DTO.PostNotificationEventParameter()
                {
                    Name = "SERVICENAME",
                    Value = serverName
                },
                new DTO.PostNotificationEventParameter()
                {
                    Name = "ANNOCOPYRIGHT",
                    Value = DateTime.Today.Year.ToString()
                }
            };
            
            ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFSendMailForMyDatacenterAutoRenew", par);
        }

        private void LogInfo(string action, string text)
        {
            if (saa != null)
            {
                autoRenewService.SetLog(
                    id: saa.IDServizioAddebitoAutomatico,
                    action: "AutoRenew DcService",
                    logType: ServiceReferences.AddebitiService.LogType.info,
                    autoRenewOrderId: Parameter.OrderId.ToString(),
                    clientIp: ClientIP,
                    companyId: saa.Company,
                    deviceId: saa.DeviceID,
                    deviceType: saa.DeviceType,
                    logText: text,
                    errorCode: null,
                    userInsert: loginInfo != null ? loginInfo.Login : UserContext.UserName
                );
            }

        }

        private void LogError(string action, string text)
        {
            if (saa != null)
            {
                autoRenewService.SetLog(
                    id: saa.IDServizioAddebitoAutomatico,
                    action: "AutoRenew DcService",
                    logType: ServiceReferences.AddebitiService.LogType.error,
                    autoRenewOrderId: Parameter.OrderId.ToString(),
                    clientIp: ClientIP,
                    companyId: saa.Company,
                    deviceId: saa.DeviceID,
                    deviceType: saa.DeviceType,
                    errorCode: "AUTREWSRV_ERR",
                    logText: text,
                    userInsert: loginInfo != null ? loginInfo.Login : UserContext.UserName
                );
            }
        }


        public override void Reverse()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Rollback();
                _technorailTransaction.Dispose();
            }
        }
    }
}
