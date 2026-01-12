using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Interfaces.Helpers.NV3;


namespace Aruba.Workflow.ArubaWF.DcServices.CloudDcs
{
    public class OpCloudDcsMigrationAccount_old : OperationBase<DTO.CloudDcsMigrationParameter, CloudDcsMigrationResult, NullWorkflowOperationValidator<DTO.CloudDcsMigrationParameter>>
    {
        AruUtilities _aruUtilities;
        const int IDTIpoPagamentoCredito = (int)ArubaPaymentTypes.Credito;
        TECHNO_SERV_ModelInterface _technoServModelInterface;
        TECHNO_SERV_ReadModelInterface _tReadModel;
        TECHNO_CLOUD_ModelInterface _technoCloudModelInterface;
        TECHNO_CLOUD_ReadModelInterface _technoCloudReadModelInterface;
        TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;
        TECHNO_COMM_ModelInterface _tCommModelInterface;
        CUST_ReadModelInterface _custReadModelInterface;
        private NotificationApiClient notificationApiClient;
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OpCloudDcsMigrationAccount_old(DTO.CloudDcsMigrationParameter parameter) : base(parameter)
        {
            _tReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
            _technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            _technoCloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
            _technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            _tCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            _technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            _custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            notificationApiClient = new NotificationApiClient(base.ClientIP);
            _aruUtilities = new AruUtilities(_custReadModelInterface, _technoCloudModelInterface, _technoServModelInterface, notificationApiClient);
        }

        public override void Run()
        {
            var migrationInfo = new CloudDcsMigrationResult();
            foreach (var login in Parameter.Logins)
            {
                //insert into log table
                
                var mInfo = new AccountMigrationInfo();
                mInfo.Id = _aruUtilities.InsertLog(login);
                mInfo.Login = login;
                try
                {

                    //get IdLogin and IdAnagrafica
                    var loginInfo = _tReadModel.GetIdLoginAndIdAnagraficaFromLogin(login);
                    if (loginInfo == null)
                    {
                        //ADD HERE LOG AND INFO
                        mInfo.Error = MessageCodesCloudDcs.ERR_CLOUDDCS_LOGINNOTFOUND.AddPar(login).ToString();
                        _aruUtilities.UpdateLog(mInfo.Id, login, false, mInfo.Error, string.Empty, string.Empty);
                        throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_LOGINNOTFOUND.AddPar(login));
                    }

                    //return only users with idstato = 2
                    var cloudComputingActiveUser = _technoCloudReadModelInterface.GetCloudComputingByIdLogin(loginInfo.IDLogin).FirstOrDefault(x=>x.ServiceState == ReadModel.Enums.CloudServiceState.Active);
                    if (cloudComputingActiveUser != null && string.IsNullOrEmpty(cloudComputingActiveUser.Username))
                    {
                        //no username in an active user
                        mInfo.Error = MessageCodesCloudDcs.ERR_CLOUDDCS_ARU_ACTIVE_BUTNOTUSERNAME.AddPar(loginInfo.IDLogin).ToString();
                        _aruUtilities.UpdateLog(mInfo.Id, login, false, mInfo.Error, string.Empty, string.Empty);
                        throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_ARU_ACTIVE_BUTNOTUSERNAME.AddPar(loginInfo.IDLogin));
                    }

                    //check if already active in CloudComputing
                    ReadModel.Enums.CloudServiceState? cloudComputingStatus = _tReadModel.GetCloudComputingStatusFromIdLogin(loginInfo.IDLogin);

                    if (cloudComputingStatus.HasValue)
                    {
                        switch (cloudComputingStatus)
                        {
                            case ReadModel.Enums.CloudServiceState.Active:
                                //already migrate or exists
                                var ccUser = _technoCloudReadModelInterface.GetCloudComputingByIdLogin(loginInfo.IDLogin).FirstOrDefault(x => x.ServiceState == ReadModel.Enums.CloudServiceState.Active);
                                mInfo.Note += "Login with IdStato = 2 and Username already set in CloudComputing ";
                                mInfo.AruUsername = ccUser.Username;
                                SetServicesUsername(loginInfo.IDLogin, ccUser.Username, login, ref mInfo);
                                _aruUtilities.UpdateLog(mInfo.Id, login, true, string.Empty, mInfo.Note, ccUser.Username);
                                break;
                            case ReadModel.Enums.CloudServiceState.InActivation:
                                //only activation
                                mInfo.Note += "Login with IdStato = 1 ";
                                _aruUtilities.UpdateLog(mInfo.Id, login, null, string.Empty, mInfo.Note, string.Empty);
                                ActiveARU(loginInfo.IDAnagrafica, loginInfo.IDLogin, login, ref mInfo);
                                break;
                            case ReadModel.Enums.CloudServiceState.WaitingForPayment:
                                var ccUserError = _technoCloudReadModelInterface.GetAllCloudComputingByIDLogin(loginInfo.IDLogin).First();
                                mInfo.Error = $"Cloud Computing record found with IdStato ({ccUserError.ServiceState}) different from 1 or 2. Login:{ loginInfo.IDLogin}";
                                _aruUtilities.UpdateLog(mInfo.Id, login, false, mInfo.Error, string.Empty, ccUserError.Username);
                                break;

                        }
                    }
                    else
                    {
                        //Workflow complete
                        mInfo.Note += "Login to migrate ";
                        _aruUtilities.UpdateLog(mInfo.Id, login, null, string.Empty, mInfo.Note, string.Empty);
                        CreateAru(loginInfo, login, ref mInfo);
                        ActiveARU(loginInfo.IDAnagrafica, loginInfo.IDLogin, login, ref mInfo);
                    }
                    

                }
                catch (Exception ex)
                {
                    mInfo.Error = ex.Message;
                   _aruUtilities.UpdateLog(mInfo.Id, login, false, mInfo.Error, string.Empty, string.Empty);
                }
                migrationInfo.MigrationResult.Add(mInfo);
            }

            Result = migrationInfo;
            
        }


        /// <summary>
        /// create cloudComputing record, billing, owner and correlation data records
        /// </summary>
        /// <param name="loginInfo"></param>
        /// <param name="account"></param>
        /// <param name="mInfo"></param>
        private void CreateAru(CloudDcsLoginInfo loginInfo, string account, ref AccountMigrationInfo mInfo)
        {
            //main curse
            //no ARU standard way
            var tableNameLink = ConfigurationManager.AppSettings["Cloud.TableNameLink"];
            decimal tresholdCredit = Convert.ToDecimal(ConfigurationManager.AppSettings.Get("Cloud.TresholdCredit"));

            // Get Anagraphic Data
            var anagraphicData = _custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(loginInfo.IDAnagrafica);
            if (anagraphicData == null || anagraphicData.Anagrafica == null)
            {
                mInfo.Error = MessageCodesCloud.ERR_CLOUD_CUSTOMERID_NOT_FOUND.AddPar(loginInfo.IDAnagrafica).ToString();
                _aruUtilities.UpdateLog(mInfo.Id, account, false, mInfo.Error, string.Empty, string.Empty);
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CUSTOMERID_NOT_FOUND.AddPar(loginInfo.IDAnagrafica));
            }
            //languace code
            var languageCode = anagraphicData.DatiAggiuntivi != null ? anagraphicData.DatiAggiuntivi.CommLanguage : "it";

            using (var transation = new TransactionScope())
            {
                var cloudComputingToInsert = new DTO.CloudComputing();
                cloudComputingToInsert.IDLogin = (int)loginInfo.IDLogin;
                cloudComputingToInsert.ServiceState = DTO.Enums.CloudServiceState.InActivation;
                cloudComputingToInsert.ThresholdAlertSMS = tresholdCredit;
                cloudComputingToInsert.LanguageCode = languageCode;
                cloudComputingToInsert.SMSAlert = false;
                cloudComputingToInsert.CompanyID = 1;
                cloudComputingToInsert.ParentCompanyID = null;
                #region reseller commented
                //reseller
                //if (Parameter.ResellerInfo != null)
                //{
                //    cloudComputingToInsert.UserType = CloudComputingUserType.Reseller;

                //    cloudComputingToInsert.ResellerName = Parameter.ResellerInfo.ResellerName;
                //    cloudComputingToInsert.ResellerTag = Parameter.ResellerInfo.ResellerTag;

                //    if (Parameter.ResellerInfo.PaymentTypeIdFido.HasValue)
                //    {
                //        ArubaPaymentTypes paymentTypeFido;
                //        if (!Enum.TryParse(Parameter.ResellerInfo.PaymentTypeIdFido.Value.ToString(), true, out paymentTypeFido))
                //        {
                //            throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_WRONG_PAYMENTTYPE.AddPar(Parameter.ResellerInfo.PaymentTypeIdFido.Value));
                //        }

                //        cloudComputingToInsert.PaymentTypeId = Parameter.ResellerInfo.PaymentTypeIdFido;
                //    }
                //}
                //else
                //{
                #endregion
                cloudComputingToInsert.UserType = CloudComputingUserType.User;
                //}
                //Add new record in CloudComputing
                var cloudComputingId = _technoCloudModelInterface.InsertCloudComputing(cloudComputingToInsert);

                //Add billing Info
                if (cloudComputingId > 0)
                {
                    mInfo.Note += $" | Add record in CloudComputing with id {cloudComputingId}";
                    _aruUtilities.UpdateLog(mInfo.Id, account, null, string.Empty, mInfo.Note, string.Empty);
                    var billingDataId = 0;
                    DTO.ServiceBillingData billingData = null;
                    #region reseller commented
                    //if (Parameter.ResellerOwnerData != null)
                    //{
                    //    billingData = new DTO.ServiceBillingData
                    //    {
                    //        VatNumber = Parameter.ResellerOwnerData.VatNumber,
                    //        Address = Parameter.ResellerOwnerData.Address,
                    //        City = Parameter.ResellerOwnerData.City,
                    //        Country = Parameter.ResellerOwnerData.Country,
                    //        CustomerId = Parameter.CustomerID,
                    //        Email = Parameter.ResellerOwnerData.Email,
                    //        DocumentNumber = Parameter.ResellerOwnerData.DocumentNumber,
                    //        FaxNumber = Parameter.ResellerOwnerData.FaxNumber,
                    //        FiscalCode = Parameter.ResellerOwnerData.FiscalCode,
                    //        Name = Parameter.ResellerOwnerData.Name,
                    //        PhoneNumber = Parameter.ResellerOwnerData.Name,
                    //        Province = Parameter.ResellerOwnerData.Province,
                    //        Surname = Parameter.ResellerOwnerData.Surname,
                    //        UserTypeIdIn = Parameter.ResellerOwnerData.UserTypeIdIn,
                    //        ZipCode = Parameter.ResellerOwnerData.ZipCode
                    //    };
                    //}
                    //else
                    //{
                    #endregion
                    billingData = CloudHelper.ConvertAnagraphicDataToBillingData(anagraphicData);
                    //}
                    var retBillingData = _tCommModelInterface.InsertServiceBillingData(billingData);
                    if (retBillingData.ReturnValue > 0)
                    {
                        billingDataId = retBillingData.ReturnValue;
                    }
                    else
                    {
                        mInfo.Error = MessageCodesCloud.ERR_CLOUD_BILLING_DATA_INSERT_FAILED.AddPar(retBillingData.DescErrore).ToString();
                        _aruUtilities.UpdateLog(mInfo.Id, account, false, mInfo.Error, string.Empty, string.Empty);
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_BILLING_DATA_INSERT_FAILED.AddPar(retBillingData.DescErrore));
                    }
                    //Insert Owner data
                    var ownerDataId = 0;
                    DTO.ServiceOwnerData ownerData = null;
                    #region reseller commented
                    //if (Parameter.ResellerOwnerData != null)
                    //{
                    //    ownerData = Parameter.ResellerOwnerData;
                    //}
                    //else
                    //{
                    #endregion
                    ownerData = CloudHelper.ConvertAnagraphicDataToOwnerData(anagraphicData);
                    //}
                    var retOwnerData = _tCommModelInterface.InsertServiceOwnerData(ownerData);
                    if (retOwnerData.ReturnValue > 0)
                    {
                        ownerDataId = retOwnerData.ReturnValue;
                    }
                    else
                    {
                        mInfo.Error = MessageCodesCloud.ERR_CLOUD_OWNER_DATA_INSERT_FAILED.AddPar(retOwnerData.DescErrore).ToString();
                        _aruUtilities.UpdateLog(mInfo.Id, account, false, mInfo.Error, string.Empty, string.Empty);
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_OWNER_DATA_INSERT_FAILED.AddPar(retOwnerData.DescErrore));
                    }

                    //Insert correlation
                    var correlationServiceData = new DTO.CorrelationServiceData()
                    {
                        ServiceBillingDataId = billingDataId,
                        ServiceOwnerDataId = ownerDataId,
                        ServiceTabId = cloudComputingId,
                        ServiceTabName = tableNameLink
                    };
                    var retCorrelationServiceData = _tCommModelInterface.InsertCorrelationServiceData(correlationServiceData);

                    if (retCorrelationServiceData.ReturnValue <= 0)
                    {

                        mInfo.Error = MessageCodesCloud.ERR_CLOUD_CORRELATION_SERVICE_DATA_INSERT_FAILED.AddPar(retCorrelationServiceData.DescErrore).ToString();
                        _aruUtilities.UpdateLog(mInfo.Id, account, false, mInfo.Error, string.Empty, string.Empty);
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CORRELATION_SERVICE_DATA_INSERT_FAILED.AddPar(retCorrelationServiceData.DescErrore));
                    }

                }
                else
                {
                    mInfo.Error = MessageCodesCloudDcs.ERR_CLOUDDCS_CLOUDCOMPUTINGFAILED.AddPar(account).ToString();
                    _aruUtilities.UpdateLog(mInfo.Id, account, false, mInfo.Error, string.Empty, string.Empty);
                    throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_CLOUDCOMPUTINGFAILED.AddPar(account));

                }
               
                mInfo.Note += " | CloudComputing, Billing and Owner data records inserted";
                _aruUtilities.UpdateLog(mInfo.Id, account, null, string.Empty, mInfo.Note, string.Empty);
                transation.Complete();


            }
        }

        /// <summary>
        /// check user in cloud if already exists, create it and save contacts
        /// </summary>
        /// <param name="IdLogin"></param>
        /// <param name="login"></param>
        /// <param name="mInfo"></param>
        private void ActiveARU(int IdAnagrafica, int IdLogin, string login, ref AccountMigrationInfo mInfo)
        {

            //get CloudComputing records
            var ccUsers = _technoCloudReadModelInterface.GetAllCloudComputingByIDLogin(IdLogin).ToList();
            //get only with IdStato = 1
            var ccUserInActivation = ccUsers.Where(x => x.ServiceState == ReadModel.Enums.CloudServiceState.InActivation).FirstOrDefault();

            if (ccUserInActivation == null)
            {
                mInfo.Error = $"login {login} not found in IdStato = 1";
                _aruUtilities.UpdateLog(mInfo.Id, login, false, mInfo.Error, string.Empty, string.Empty);
            }
            CloudServiceOwner cloudOwner = _technoCloudReadModelInterface.GetCloudOwner(ccUserInActivation.IDCloudComputing);
            if(cloudOwner == null)
            {
                mInfo.Error = MessageCodesCloudDcs.ERR_CLOUDDCS_CLOUDOWNER_NULL.AddPar(ccUserInActivation.IDCloudComputing).ToString();
                _aruUtilities.UpdateLog(mInfo.Id, login, false, mInfo.Error, string.Empty, string.Empty);
                throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_CLOUDOWNER_NULL.AddPar(ccUserInActivation.IDCloudComputing));
            }
            var companySettings = _technoCloudReadModelInterface.GetCloudCompanySettings((int)ccUserInActivation.CompanyID);
            int trialProfileID = companySettings.CouponUserProfileTrialProfileID;
            string currency = companySettings.CurrencyEUR;

            CloudUser createdUser = null;

     
            decimal thresholdCredit = ccUserInActivation.ThresholdAlertSMS ?? companySettings.SmsCreditThresholdEUR;
            int? profile = null;

            //TRIAL profile must be present only for users, resellers do not have that
            if (ccUserInActivation.ServiceType == CloudComputingServiceType.User && ccUserInActivation.PaymentTypeId == IDTIpoPagamentoCredito)
                profile = trialProfileID;

            try
            {
                #region reseller commented
                //check for reseller avoided
                //if (ccUserWaiting.ServiceType == CloudComputingServiceType.Reseller)
                //{
                //    createdUser = Create(order.CloudComputingServiceType, order.Login, thresholdCredit,
                //        cloudOwner.CommLanguage, profile, ccUserWaiting.ResellerName, order.ResellerTag, currency, order.CompanyID, order.ParentCompanyID);

                //    if (createdUser == null)
                //    {
                //        throw new Exception("Cloud user cannot be created");
                //    }

                //    //Update companyID into CloudComputing table
                //    technoCloudModelInterface.UpdateCompanyID(order.CloudComputingID, createdUser.CompanyID.Value);
                //}
                //else
                //{
                #endregion
                //Check if cloud user has been already created with the same login and company
                var alreadyCreatedUsers = _technoCloudModelInterface.GetCloudUserByLogin(login, ccUserInActivation.CompanyID.Value);
                var activeUsers = alreadyCreatedUsers.Where(u => u.Status == CloudUserStatus.Active).ToList();

                if (activeUsers.Any())
                {
                    if (activeUsers.Count > 1)
                    {
                        mInfo.Error = MessageCodesCloud.ERR_CLOUD_MULTIPLE_USER_CREATED.AddPar(ccUserInActivation.IDLogin.ToString(), alreadyCreatedUsers.Count).ToString();
                        _aruUtilities.UpdateLog(mInfo.Id, login, false, mInfo.Error, string.Empty, string.Empty);
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_MULTIPLE_USER_CREATED.AddPar(ccUserInActivation.IDLogin.ToString(), alreadyCreatedUsers.Count));
                    }
                    else
                    {

                        createdUser = activeUsers.First();
                        mInfo.Note += " | active user already exists";
                        _aruUtilities.UpdateLog(mInfo.Id, login, null, string.Empty, mInfo.Note, createdUser.Username);
                    }
                }
                //}
                else
                {
                    createdUser = _aruUtilities.Create(ccUserInActivation.ServiceType, login, thresholdCredit,
                                cloudOwner.CommLanguage, profile, ccUserInActivation.ResellerName, ccUserInActivation.ResellerTag, currency, ccUserInActivation.CompanyID, ccUserInActivation.ParentCompanyId);


                    if (createdUser == null)
                {
                    mInfo.Error = MessageCodesCloudDcs.ERR_CLOUDDCS_CLOUDUSER_NOTCREATED.AddPar(login).ToString();
                    _aruUtilities.UpdateLog(mInfo.Id, login, false, mInfo.Error, string.Empty, string.Empty);
                    throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_CLOUDUSER_NOTCREATED.AddPar(login));
                }
                }
                
            }
            catch (Exception e)
            {
                _technoCloudModelInterface.SetCloudServiceStatus(ccUserInActivation.IDCloudComputing, (int)ReadModel.Enums.CloudServiceState.ActivationKO);

                var noteText = string.Format("ARU Activation failed for migration of {0}. {1}", login, e.Message);

                _technoCloudModelInterface.InsertNote(ccUserInActivation.IDCloudComputing, "CloudComputing", noteText, "aruba\\framework"); 
                                                                                                                                  
                mInfo.Error = $"{e.Message}";
                _aruUtilities.UpdateLog(mInfo.Id, login, false, mInfo.Error, string.Empty, string.Empty);
                throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_ACTIVATIONFAILS.AddPar(login),e);
            }

            mInfo.AruUsername = createdUser.Username;
            mInfo.Note += $" | username created";
            _aruUtilities.UpdateLog(mInfo.Id, login, null, string.Empty, mInfo.Note, createdUser.Username);

            _technoCloudModelInterface.SaveUserContacts(createdUser.ID, CloudContactType.Email, cloudOwner.Email, ccUserInActivation.ParentCompanyId ?? ccUserInActivation.CompanyID);
            _technoCloudModelInterface.SaveUserContacts(createdUser.ID, CloudContactType.MobileNumber, cloudOwner.NumeroCellulare, ccUserInActivation.ParentCompanyId ?? ccUserInActivation.CompanyID);

            //IF companyID does not have a value it will not be changed in the database
            _technoCloudModelInterface.SetCloudServiceStatus(ccUserInActivation.IDCloudComputing, (int)ReadModel.Enums.CloudServiceState.Active, createdUser.ID, ccUserInActivation.CompanyID,
                    createdUser.Username);

            string cloudComputingUsername = createdUser.Username;
            if (string.IsNullOrEmpty(cloudComputingUsername))
            {
                mInfo.Error = MessageCodesCloudDcs.ERR_CLOUDDCS_USERNAME_NULL.AddPar(login).ToString();
                _aruUtilities.UpdateLog(mInfo.Id, login, false, mInfo.Error, string.Empty, string.Empty);
                throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_USERNAME_NULL.AddPar(login));  
            }

            mInfo.Note += " | contacts created";
            _aruUtilities.UpdateLog(mInfo.Id, login, null, string.Empty, mInfo.Note, createdUser.Username);

            SetServicesUsername(IdLogin, cloudComputingUsername, login, ref mInfo);

        }


        private void SetServicesUsername(int idLogin, string cloudComputingUsername, string login, ref AccountMigrationInfo mInfo)
        {
            mInfo.Note += " | updating services";
            _aruUtilities.UpdateLog(mInfo.Id, login, null, string.Empty, mInfo.Note, string.Empty);
            try
            {
                _aruUtilities.UpdateCloudDcsUsername(idLogin, cloudComputingUsername);
                mInfo.Note += " | migration completed";
                mInfo.Success = true;
                _aruUtilities.UpdateLog(mInfo.Id, login, mInfo.Success, string.Empty, mInfo.Note, string.Empty);
            }
            catch(Exception ex)
            {
                mInfo.Error = MessageCodesCloudDcs.ERR_CLOUDDCS_UPDATE_SERVICEUSERNAMEFAILED.AddPar(login).ToString();
                _aruUtilities.UpdateLog(mInfo.Id, login, false, mInfo.Error, string.Empty, string.Empty);
                throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_UPDATE_SERVICEUSERNAMEFAILED.AddPar(login),ex);
            }

        }



        public override void Reverse()
        {

        }

    }
}
