using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.WsAdminService;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.Cloud.Common;
using System.Globalization;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers.NV3;
using Aruba.Business.DTO;
using static Aruba.Business.DTO.CloudDcsActivationResult;
using System.Transactions;

namespace Aruba.Workflow.ArubaWF.DcServices.CloudDcs
{
    public class OPCloudDcsActivateARU : OperationBase<DTO.CloudDcsActivateARU, DTO.CloudDcsActivationResult, NullWorkflowOperationValidator<DTO.CloudDcsActivateARU>>
    {
        const int IDTIpoPagamentoCredito = (int)ArubaPaymentTypes.Credito;
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        AruUtilities _aruUtilities;
        TECHNO_SERV_ModelInterface _technoServModelInterface;
        TECHNO_CLOUD_ModelInterface _technoCloudModelInterface;
        TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;
        TECHNO_CLOUD_ReadModelInterface _technoCloudReadModelInterface;
        private NotificationApiClient notificationApiClient;
        TECHNO_SERV_ReadModelInterface _tReadModel;
        CUST_ReadModelInterface custReadModelInterface;
        TECHNO_COMM_ModelInterface _tCommModelInterface;

        public OPCloudDcsActivateARU(DTO.CloudDcsActivateARU parameter) : base(parameter)
        {

        }

        public override void Run()
        {
            var multiordersElaborated = new List<MigrationInfo>();
            _technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            _technoCloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
            _tReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
            _technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            _technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);
            _tCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            notificationApiClient = new NotificationApiClient(base.ClientIP);
            _aruUtilities = new AruUtilities(custReadModelInterface, _technoCloudModelInterface, _technoServModelInterface, notificationApiClient);
            try
            {

                int maxRetry = Int32.Parse(ConfigurationManager.AppSettings["Cloud.MaxNumRetryActivation"]);
                var myDatacenterLoginToAruQueueInfo = _tReadModel.GetMultiOrderIdsToActivateCloudComputing();
                foreach (MyDatacenterLoginToAruQueueInfo myLoginToAruQueueDetails in myDatacenterLoginToAruQueueInfo)
                {
                    //set if null
                    myLoginToAruQueueDetails.NumRetry = myLoginToAruQueueDetails.NumRetry == null ? 0 : myLoginToAruQueueDetails.NumRetry;
                    
                    var activationResult = new MigrationInfo() { Multiorder = myLoginToAruQueueDetails.IdMultiOrdine };
                    if(myLoginToAruQueueDetails.NumRetry >= maxRetry)
                    {
                        activationResult.Elaborate = true;
                        activationResult.Note = $"raggiunto il numero massimo di tentativi ({maxRetry})";
                        activationResult.Error = string.Empty;
                        multiordersElaborated.Add(activationResult);
                        continue;
                    }
                    _aruUtilities.IncrementNumRetry(myLoginToAruQueueDetails.IdMyDatacenterLoginToAruQueue);
                    try
                    {
                        var IdLogin = 0;
                        var login = string.Empty;
                        if (myLoginToAruQueueDetails.IdLogin == null)
                        {
                            IdLogin = _tReadModel.GetIDLoginFromMultiorderID(myLoginToAruQueueDetails.IdMultiOrdine).Value;
                        }
                        else
                        {
                            IdLogin = (int)myLoginToAruQueueDetails.IdLogin;
                        }

                        activationResult.Note += $"IdLogin {IdLogin} | ";

                        login = _tReadModel.GetLoginNameByLoginIds(new List<int>() { IdLogin }).FirstOrDefault().Login;

                        var ccRecords = _technoCloudReadModelInterface.GetAllCloudComputingByIDLogin(IdLogin);

                        #region Active (idStato 2)
                        var ccActive = ccRecords.Where(x => x.ServiceState == ReadModel.Enums.CloudServiceState.Active).ToList();
                        if (ccActive.Any())
                        {
                            if (ccActive.Count == 1)
                            {
                                activationResult.Note += "step 1/3 CloudComputing already Active | ";
                                var servicesToUpdate = _tReadModel.GetServicesToBeUpdatedWithCloudDcsUsername(myLoginToAruQueueDetails.IdMultiOrdine);
                                var username = _tReadModel.GetAruFromCloudComputingByIdLogin(IdLogin);
                                UpdateServicesWithCloudDcsUsername(servicesToUpdate, username);
                                activationResult.Note += $"step 2/3 Services updated | ";
                                _technoServModelInterface.UpdateMyDatacenterLoginToAruQueue(myLoginToAruQueueDetails.IdMultiOrdine, string.Empty, true);
                                activationResult.Note += $"step 3/3 Activation completed.";
                                activationResult.Elaborate = true;
                                multiordersElaborated.Add(activationResult);
                                continue;
                            }
                            else
                            {
                                activationResult.Error = $"Found in CloudComputing more than 1 record Active for IdLogin {IdLogin}.";
                                throw new Exception(activationResult.Error);
                            }
                        }
                        #endregion

                        #region InActivation (IdStato 1)
                        //search record in 1 InActivation
                        var ccInActivation = ccRecords.Where(x => x.ServiceState == ReadModel.Enums.CloudServiceState.InActivation).ToList();
                        if (ccInActivation.Any())
                        {
                            throw new CloudDcsActivationException("record already in activation by another wf, skip and close MO position in queue");
                        }
                        #endregion

                        #region WaitingForPayment (IdStato 6)
                        //record in 6 waitingForPayment
                        ReadModel.CloudComputing ccInWaitingPayment = null;
                        var recordsInWaitingPayment = ccRecords.Where(x => x.ServiceState == ReadModel.Enums.CloudServiceState.WaitingForPayment);

                        if (recordsInWaitingPayment.Any())
                        {

                            if (recordsInWaitingPayment.Count() == 1)
                            {
                                if (myLoginToAruQueueDetails.IdCloudComputing == null)
                                {
                                    throw new CloudDcsActivationException("a record in status 6 already exists created by another wf, skip and close MO position in queue");
                                }
                                else
                                {
                                    //the process probably stopped badly, restart from here
                                    var loginInfo = _tReadModel.GetIdLoginAndIdAnagraficaFromLogin(login);
                                    ccInWaitingPayment = CreateAru(loginInfo, login);
                                    _technoServModelInterface.SetCloudComputingIdInMyDatacenterLoginToAruQueue(myLoginToAruQueueDetails.IdMultiOrdine, ccInWaitingPayment.IDCloudComputing);
                                    activationResult.Note += $"Creation CloudComputing record and anagrafica infos";
                                }
                            }
                            else
                            {
                                throw new Exception($"CloudComputing with more than 1 record with IdStato = 6 for IdLogin {IdLogin}");
                            }

                        }
                        else
                        {
                            //no record , start the complete process
                            var loginInfo = _tReadModel.GetIdLoginAndIdAnagraficaFromLogin(login);
                            ccInWaitingPayment = CreateAru(loginInfo, login);
                            _technoServModelInterface.SetCloudComputingIdInMyDatacenterLoginToAruQueue(myLoginToAruQueueDetails.IdMultiOrdine, ccInWaitingPayment.IDCloudComputing);
                            activationResult.Note += $"Creation CloudComputing record and anagrafica infos";
                        }
                        #endregion

                        #region Activation

                        CloudServiceOwner cloudOwner = _technoCloudReadModelInterface.GetCloudOwner(ccInWaitingPayment.IDCloudComputing);
                        var companySettings = _technoCloudReadModelInterface.GetCloudCompanySettings((int)ccInWaitingPayment.CompanyID);
                        int trialProfileID = companySettings.CouponUserProfileTrialProfileID;
                        string currency = companySettings.CurrencyEUR;

                        CloudUser createdUser = null;

                        decimal thresholdCredit = ccInWaitingPayment.ThresholdAlertSMS ?? companySettings.SmsCreditThresholdEUR;
                        int? profile = null;

                        //TRIAL profile must be present only for users, resellers do not have that
                        if (ccInWaitingPayment.ServiceType == CloudComputingServiceType.User && ccInWaitingPayment.PaymentTypeId == IDTIpoPagamentoCredito)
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
                            var alreadyCreatedUsers = _technoCloudModelInterface.GetCloudUserByLogin(login, ccInWaitingPayment.CompanyID.Value);
                            var activeUsers = alreadyCreatedUsers.Where(u => u.Status == CloudUserStatus.Active).ToList();

                            if (activeUsers.Any())
                            {
                                if (activeUsers.Count > 1)
                                {
                                    activationResult.Error = $"Cannot process order for login {IdLogin} because there are {activeUsers.Count} users created. Please clean users before continue.";
                                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_MULTIPLE_USER_CREATED.AddPar(ccInWaitingPayment.IDLogin.ToString(), alreadyCreatedUsers.Count));
                                }
                                else
                                {
                                    createdUser = activeUsers.First();
                                    activationResult.Note += $"step 1/7 User already active |";
                                }
                            }
                            //}
                            else
                            {
                                activationResult.Note += $"step 1/7 Creating User |";
                                createdUser = Create(ccInWaitingPayment.ServiceType, login, thresholdCredit, cloudOwner.CommLanguage, profile, ccInWaitingPayment.ResellerName, ccInWaitingPayment.ResellerTag, currency, ccInWaitingPayment.CompanyID, ccInWaitingPayment.ParentCompanyId);

                                if (createdUser == null)
                                {
                                    activationResult.Error = $"Cloud user cannot be created";
                                    throw new Exception("Cloud user cannot be created");
                                }
                            }

                        }
                        catch (Exception e)
                        {

                            var noteText = string.Format("ARU Activation failed for multiorder {0}. {1}", myLoginToAruQueueDetails.IdMultiOrdine, e.Message);
                            activationResult.Error = noteText + e.Message;
                            _technoCloudModelInterface.InsertNote(ccInWaitingPayment.IDCloudComputing, "CloudComputing", noteText, "aruba\\framework"); //change note?
                            _technoServModelInterface.UpdateMyDatacenterLoginToAruQueue(myLoginToAruQueueDetails.IdMultiOrdine, e.Message, false);
                            throw;
                        }

                        //creazione contatti se non esistono
                        _technoCloudModelInterface.SaveUserContacts(createdUser.ID, CloudContactType.Email, cloudOwner.Email, ccInWaitingPayment.ParentCompanyId ?? ccInWaitingPayment.CompanyID);
                        _technoCloudModelInterface.SaveUserContacts(createdUser.ID, CloudContactType.MobileNumber, cloudOwner.NumeroCellulare, ccInWaitingPayment.ParentCompanyId ?? ccInWaitingPayment.CompanyID);
                        activationResult.Note += "step 2/7 contacts created |";


                        string cloudComputingUsername = createdUser.Username;
                        activationResult.Note += $"step 3/7  ARU: {cloudComputingUsername} | ";
                        var listofServices = _tReadModel.GetServicesToBeUpdatedWithCloudDcsUsername(myLoginToAruQueueDetails.IdMultiOrdine);
                        UpdateServicesWithCloudDcsUsername(listofServices, cloudComputingUsername);
                        activationResult.Note += $"step 4/7 Services updated | ";
                        try
                        {
                            SendNotifications(createdUser, companySettings, IdLogin, login, (int)cloudOwner.IDAnagrafica, myLoginToAruQueueDetails.IdMultiOrdine);
                            activationResult.Note += $"step 5/7 comunications send | ";
                        }
                        catch (Exception ex)
                        {
                            activationResult.Error = ex.Message;
                            throw new Exception(activationResult.Error);
                        }

                        //IF companyID does not have a value it will not be changed in the database
                        _technoCloudModelInterface.SetCloudServiceStatus(ccInWaitingPayment.IDCloudComputing, (int)ReadModel.Enums.CloudServiceState.Active, createdUser.ID, ccInWaitingPayment.CompanyID, createdUser.Username);
                        activationResult.Note += $"step 6/7 Status Active | ";

                        _technoServModelInterface.UpdateMyDatacenterLoginToAruQueue(myLoginToAruQueueDetails.IdMultiOrdine, string.Empty, true);
                        activationResult.Note = $"Activation completed.";
                        activationResult.Elaborate = true;
                        multiordersElaborated.Add(activationResult);



                        #endregion
                    }
                    catch (CloudDcsActivationException ex)
                    {
                        _technoServModelInterface.UpdateMyDatacenterLoginToAruQueue(myLoginToAruQueueDetails.IdMultiOrdine, ex.Message, true);
                        activationResult.Elaborate = true;
                        multiordersElaborated.Add(activationResult);
                    }
                    catch (Exception ex)
                    {
                        _technoServModelInterface.UpdateMyDatacenterLoginToAruQueue(myLoginToAruQueueDetails.IdMultiOrdine, ex.Message, false);
                        activationResult.Error = ex.Message;
                        multiordersElaborated.Add(activationResult);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_ACTIVATE_ARU.AddPar($"{ex.Message}"));
            }

            Result = new CloudDcsActivationResult() { MigrationResults = multiordersElaborated };
        }

        public override void Reverse()
        {

        }

        private CloudUser Create(CloudComputingServiceType type, string login, decimal? thresholdCredit,
                string language, int? profile, string resellerName, string resellerTag, string currency, int? companyID, int? parentCompanyID)
        {
            switch (type)
            {
                case CloudComputingServiceType.User:
                    if (!companyID.HasValue)
                        throw new Exception("Order does not have a CompanyID, User creation failed");

                    return _technoCloudModelInterface.CreateCloudUser(login, thresholdCredit, language, currency, companyID.Value, profile);

                #region reseller code commented
                //case CloudComputingServiceType.Reseller:
                //    if (!parentCompanyID.HasValue)
                //        throw new Exception("Order does not have a ParentCompanyID, Reseller creation failed");

                //    int resellerPricelistID = _technoCloudModelInterface.GetDefaultPricelistID(parentCompanyID.Value, currency);

                //    return _technoCloudModelInterface.CreateCloudReseller(resellerName, resellerTag, thresholdCredit, login, resellerPricelistID, parentCompanyID.Value);
                #endregion
                default: throw new Exception("Order does not have a CompanyID, User creation failed");

            }
            //return null;
        }

        private AnagraficaExtended GetAnagrafica(int CustomerID)
        {
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var anagraphicData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(CustomerID);
            if (anagraphicData == null || anagraphicData.Anagrafica == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CUSTOMERID_NOT_FOUND.AddPar(CustomerID));
            }

            return anagraphicData;
        }

        private ApiResult<SendNotificationResponse> SendSmsNotification(string mobileNumber, string langIsoCode, List<NTF.Parameter> parameters, NTF.AdditionalInfo additionalInfo, object customInfo)
        {

            SendNotificationRequest requestSendNotification = new SendNotificationRequest(
                        NV3ServiceType.Cloud,
                        NV3NotificationType.CloudUserActivation,
                        langIsoCode);

            requestSendNotification.AddRecipent(mobileNumber, Recipient.AddressTypes.Phone);

            parameters.ForEach(parameter =>
            {
                if (parameter.ParameterName == "CLOUDPASSWORD")
                    requestSendNotification.AddParameter(parameter.ParameterName, parameter.ParameterValue, true);
                else
                    requestSendNotification.AddParameter(parameter.ParameterName, parameter.ParameterValue);
            });
            requestSendNotification.AddAdditionalParams(additionalInfo.CustomerID, additionalInfo.CompanyID, additionalInfo.UniqueContextCode, customInfo);
            var result = notificationApiClient.SendNotification(requestSendNotification);
            result.EnsureSuccess();
            return result;
        }

        private void SendNotifications(CloudUser user, CloudCompanySettings companySettings, int idLogin, string login, int idAnagrafica, string IdMultiOrdine)
        {

            var uniqueContextCode = $"ARU_ACT_{idLogin.ToString()}_{IdMultiOrdine.Trim()}";
            var tableNameLink = ConfigurationManager.AppSettings["Cloud.TableNameLink"];

            #region parameter not used
            //string techPanelUrl = companySettings.CompanyTechpanelUrl;
            //string customerAreaUrl = companySettings.CompanyCustomerAreaUrl;
            //string customerCareEmail = companySettings.CustomerCareEmailAddress;
            //string emailSignature = companySettings.CompanyEmailSignature;
            //string companyCartUrl = companySettings.CompanyCartUrl;
            //string companyWebsite = companySettings.CompanyMainWebSite;
            #endregion

            var cloudComputing = _technoCloudReadModelInterface.GetCloudComputingByIdLogin(idLogin).First();
            var serviceOwnerData = _technoCommReadModelInterface.GetOwnerData(cloudComputing.IDCloudComputing, tableNameLink);
            CloudServiceOwner cloudOwner = _technoCloudReadModelInterface.GetCloudOwner(cloudComputing.IDCloudComputing);

            var anagrafica = GetAnagrafica(idAnagrafica);

            bool shouldSendSMS = !string.IsNullOrEmpty(cloudOwner.NumeroCellulare);
            //&& order.CloudComputingServiceType == CloudComputingServiceType.User

            #region NV2 UserActivation || ResellerActivation

            var recipients = new List<NTF.Recipient>()
                {
                    new NTF.Recipient(anagrafica.Anagrafica.Email,NTF.AddressTypes.Mail)
                };

            var parameters = new List<NTF.Parameter>()
                {
                    new NTF.Parameter("COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                    new NTF.Parameter("P:COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                    new NTF.Parameter("LOGIN", login),
                    new NTF.Parameter("P:LOGIN", login),
                    new NTF.Parameter("USERNAME", user.Username),
                    new NTF.Parameter("CLOUDPASSWORD", user.Password),
                };

            #region reseller commented
            //if (order.CloudComputingServiceType == CloudComputingServiceType.Reseller)
            //{
            //    var businessName = (cloudOwner.IDTipoUtenteInt == (int)ReadModel.STD_TipoUtente.Persona_Fisica) ? cloudOwner.CognomeRs : serviceOwnerData.BusinessName;
            //    parameters.AddRange(new[] {
            //        new NTF.Parameter("BUSINESSNAME", businessName),
            //        new NTF.Parameter("COMPANY_CART_LINK", companyCartUrl) });
            //}
            //else
            //{
            #endregion

            parameters.AddRange(new[] {
                        new NTF.Parameter("COGNOMEORAGIONESOCIALE", anagrafica.Anagrafica.CognomeRs),
                        new NTF.Parameter("NOME", anagrafica.Anagrafica.Nome),
                        new NTF.Parameter("CLOUDPASSWORDSMS", shouldSendSMS ? 1 : 0),
                        new NTF.Parameter("ORDERID", IdMultiOrdine.Trim())
                        });

            //}

            var languageIsoCode = anagrafica.DatiAggiuntivi != null ? anagrafica.DatiAggiuntivi.CommLanguage : string.Empty;
            NTF.AdditionalInfo additionalInfo = new NTF.AdditionalInfo()
            {
                CompanyID = 1,
                CustomerID = idAnagrafica,
                UniqueContextCode = uniqueContextCode
            };
            var customInfo = new
            {
                CompanyCode = "ARUBA"
            };

            var isNotificationSent = NTF.NotificationsCaller.IsNotificationSent(NTF.ServiceTypes.CLOUD, NTF.NotificationTypes.UserActivation, null, null, null, uniqueContextCode);
            if (!isNotificationSent)
            {
                #region cloud notification 
                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.CLOUD,
                    notificationType: NTF.NotificationTypes.UserActivation,//order.CloudComputingServiceType == CloudComputingServiceType.Reseller ? NTF.NotificationTypes.ResellerActivation : NTF.NotificationTypes.UserActivation,
                    recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: languageIsoCode,
                    additionalInfo: additionalInfo,
                    customInfo: customInfo);
                #endregion
            }


            #endregion

            if (shouldSendSMS)//&& order.CloudComputingServiceType != CloudComputingServiceType.Reseller)
            {
                SendSmsNotification(cloudOwner.NumeroCellulare, languageIsoCode, parameters, additionalInfo, customInfo);
            }


        }

        private void UpdateServicesWithCloudDcsUsername(List<MyDatacenterOrderInfoForCloudDcsUpdate> servicesToUpdate, string cloudComputingUsername)
        {

            foreach (var s in servicesToUpdate)
            {
                //serviceId = s.IdServizio;
                switch ((int)s.IdArticolo)
                {
                    case 35:
                        //update server
                        _technoServModelInterface.MyDatacenterUpdateServiceCloudDcsUsername(DTO.Enums.MyDatacenterModuleType.Server, s.IdServizio, cloudComputingUsername);
                        break;
                    case 6192:
                        //update switch
                        _technoServModelInterface.MyDatacenterUpdateServiceCloudDcsUsername(DTO.Enums.MyDatacenterModuleType.Switch, s.IdServizio, cloudComputingUsername);
                        break;

                    case 6193:
                        //update firewall
                        _technoServModelInterface.MyDatacenterUpdateServiceCloudDcsUsername(DTO.Enums.MyDatacenterModuleType.Firewall, s.IdServizio, cloudComputingUsername);
                        break;
                    case 6866:
                        //update smartstorage
                        _technoServModelInterface.MyDatacenterUpdateServiceCloudDcsUsername(DTO.Enums.MyDatacenterModuleType.BoxStorage, s.IdServizio, cloudComputingUsername);
                        break;

                    default:
                        throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_SERVICENOTMAPPED.AddPar(new string[] { s.IdServizio.ToString(), s.IdArticolo.ToString() }));
                        //break;
                }
            }
        }

        /// <summary>
        /// Create CloudComputing record and Anagrafica records
        /// </summary>
        /// <param name="loginInfo"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        private ReadModel.CloudComputing CreateAru(CloudDcsLoginInfo loginInfo, string account)
        {
            //main curse
            //no ARU standard way
            var tableNameLink = ConfigurationManager.AppSettings["Cloud.TableNameLink"];
            decimal tresholdCredit = Convert.ToDecimal(ConfigurationManager.AppSettings.Get("Cloud.TresholdCredit"));

            // Get Anagraphic Data
            var anagraphicData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(loginInfo.IDAnagrafica);
            if (anagraphicData == null || anagraphicData.Anagrafica == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CUSTOMERID_NOT_FOUND.AddPar(loginInfo.IDAnagrafica));
            }
            //languace code
            var languageCode = anagraphicData.DatiAggiuntivi != null ? anagraphicData.DatiAggiuntivi.CommLanguage : "it";

            using (var transation = new TransactionScope())
            {
                var cloudComputingToInsert = new DTO.CloudComputing();
                cloudComputingToInsert.IDLogin = (int)loginInfo.IDLogin;
                cloudComputingToInsert.ServiceState = DTO.Enums.CloudServiceState.WaitingForPayment;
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
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CORRELATION_SERVICE_DATA_INSERT_FAILED.AddPar(retCorrelationServiceData.DescErrore));
                    }

                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_CLOUDCOMPUTINGFAILED.AddPar(account));

                }
                var cc = _technoCloudReadModelInterface.GetAllCloudComputingByIDLogin(loginInfo.IDLogin).ToList().Where(x => x.ServiceState == ReadModel.Enums.CloudServiceState.WaitingForPayment).FirstOrDefault();
                if (cc == null)
                {
                    throw new Exception("No record with idStato = 6 just created found");
                }
                transation.Complete();


                return cc;

            }
        }

    }

    public class CloudDcsActivationException : Exception
    {
        public CloudDcsActivationException()
        {

        }
        public CloudDcsActivationException(string message)
        : base(message)
        {
        }

        public CloudDcsActivationException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}