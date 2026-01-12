using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using Aruba.ServiceReferences.CloudComputing;
using CloudServiceState = Aruba.Business.ReadModel.Enums.CloudServiceState;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using ValidationVatNumberVIESState = Aruba.Business.DTO.Enums.ValidationVatNumberVIESState;
using Voucher = Aruba.Business.ReadModel.Voucher;
using VoucherDTO = Aruba.Business.DTO.Voucher;
using Aruba.Workflow.Cloud.Common;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Interfaces.Helpers.NV3;

namespace Aruba.Workflow.Cloud
{
    public class OpActivateOrdersCloud : OperationBase<DTO.ActivateCloudOrders, ActivateCloudOrdersResult, NullWorkflowOperationValidator<DTO.ActivateCloudOrders>>
    {
        const int IDTIpoPagamentoCredito = (int)ArubaPaymentTypes.Credito;
        const int IDArticolo_ArubaCloudStart = 7507;
        const int IDArticolo_ArubaCloudStartPro = 7508;
        const string CompanyCode = "Aruba";

        private TECHNO_CLOUD_ReadModelInterface technoCloudReadModelInterface;
        private TECHNO_CLOUD_ModelInterface technoCloudModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private TECHNO_CUST_ModelInterface technoCustModelInterface;
        private CUST_ReadModelInterface custReadModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private NotificationApiClient notificationApiClient;
        ActivateCloudOrdersResult.ActivateCloudOrdersResultItem resultItem;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public bool ForceOderToValidate
        {
            get
            {
                bool res = false;
                bool.TryParse(ConfigurationManager.AppSettings["ForceOderToValidate"], out res);
                return res;
            }
        }

        private bool FreeCreditVoucher(CloudRechargeOrder order)
        {
            try
            {
                string[] freeCreditVoucherCodes = ConfigurationManager.AppSettings["FreeCreditVoucherCodes"].ToString().Split(',');
                return freeCreditVoucherCodes.Contains(order.CodiceVoucher);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public OpActivateOrdersCloud(DTO.ActivateCloudOrders parameter) : base(parameter)
        {

        }

        public override void Reverse() { }

        #region UTILS
        private static void AppendLogFormat(StringBuilder errorMessage, CloudRechargeOrder order, ActivateCloudOrdersResult.ActivateCloudOrdersResultItem resultItem, string stackTrace)
        {
            if (errorMessage.Length > 0)
                errorMessage.AppendFormat(", {0}", Environment.NewLine);
            errorMessage.AppendFormat("Order: {0}, Message: {1}", order.OrderID, resultItem.Message, stackTrace);

            if (!string.IsNullOrEmpty(stackTrace))
                errorMessage.AppendFormat(", StackTrace: {0}", stackTrace);
        }

        private CloudCompanySettings GetCompanySettings(CloudRechargeOrder order)
        {
            //DEFAULT TO ARUBA
            int companyID = order.ParentCompanyID ?? (order.CompanyID ?? CloudConfig.ArubaCompanyId);

            return technoCloudReadModelInterface.GetCloudCompanySettings(companyID);
        }

        private bool CloudComputingStatusIsValid(CloudRechargeOrder order)
        {
            return (order.CloudStatus == CloudServiceState.InActivation
                    || order.CloudStatus == CloudServiceState.ActivationKO
                    || order.CloudStatus == CloudServiceState.Active);
        }

        public bool IsFirstOrder(CloudRechargeOrder order)
        {
            CloudServiceState serviceState = technoCloudReadModelInterface.GetCloudComputingByServiceID(order.CloudComputingID).ServiceState;
            return serviceState == CloudServiceState.InActivation || serviceState == CloudServiceState.ActivationKO;
        }

        private bool OrderIsDiscarded(CloudRechargeOrder order)
        {
            var orderFromDB = technoCloudReadModelInterface.GetOrderDetails(order.OrderID, false);

            if (orderFromDB != null)
            {
                var orderDiscarded = orderFromDB.Discarded ?? false;
                return orderDiscarded;
            }

            throw new Exception("Cannot find order in DB");
        }

        private void InsertNote(int cloudComputingID, string note)
        {
            technoCloudModelInterface.InsertNote(cloudComputingID, "CloudComputing", note, "aruba\\framework");
        }

        public bool OrderMustBeValidatedBeforeProvisioning(CloudRechargeOrder order)
        {
            CloudServiceOwner cloudOwner = technoCloudReadModelInterface.GetCloudOwner(order.CloudComputingID);

            if (!CloudConfig.UseClassicAtivationWorkflow
                && IsFirstOrder(order)
                && (order.CloudComputingServiceType == CloudComputingServiceType.User
                    && order.RechargeStatus != CloudRechargeStatus.Validated)
               )
            {
                if (string.IsNullOrEmpty(cloudOwner.NumeroCellulare))
                {
                    InsertNote(order.CloudComputingID, $"{DateTime.Now} Richiesta validazione primo ordine in quanto cellulare non specificato");
                    return true;
                }

                using (var client = new FPSWebApiCaller())
                {
                    try
                    {
                        var response = client.GetRiskAssessment(order.OrderID.ToString()).Result;
                        if (response.Result)
                        {
                            InsertNote(order.CloudComputingID, $"{DateTime.Now} Richiesta validazione primo ordine in quanto ritenuto sospetto da FPS RiskAssessment");
                            return true;
                        }
                    }
                    catch (Exception ex)
                    {
                        if (ex.InnerException is FPSResponseException)
                        {
                            var fex = (FPSResponseException)ex.InnerException;
                            if (fex.StatusCode == System.Net.HttpStatusCode.NotFound)
                            {
                                InsertNote(order.CloudComputingID, $"{DateTime.Now} Richiesta validazione primo ordine in quanto non presente alcun FPS RiskAssessment");
                                return true;
                            }
                        }

                        InsertNote(order.CloudComputingID, $"{DateTime.Now} Controllo FPS RiskAssessment non attuato in quanto:\n{ex}");
                        return true;
                    }
                }
            }

            return false;
        }

        private bool IsViesValid(ValidationVatNumberVIES viesResult)
        {
            return viesResult != null && (IsViesStateValid(viesResult.State));
        }

        private bool IsViesStateValid(ReadModel.Enums.ValidationVatNumberVIESState viesState)
        {
            return viesState == ReadModel.Enums.ValidationVatNumberVIESState.CountryNotInEU ||
               viesState == ReadModel.Enums.ValidationVatNumberVIESState.Valid;
        }
        #endregion

        public override void Run()
        {
            technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            technoCloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            technoCustModelInterface = new TECHNO_CUST_ModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            bool completeSuccess = true;
            StringBuilder errorMessage = new StringBuilder("");
            notificationApiClient = new NotificationApiClient(base.ClientIP);
            Result = new ActivateCloudOrdersResult();
            // the returned ienumerable can be here materialized since it's coming from a sp
            // this will prevent any possible further enumeration
            var orders = technoCloudReadModelInterface.GetNotProcessedPaidOrders(Parameter.NumberOfOrders).ToList();

            //Used to limit activation to specific users
            if (Parameter.ProcessOnlyLogins != null && Parameter.ProcessOnlyLogins.Any())
            {
                orders = orders.Where(o => Parameter.ProcessOnlyLogins.Contains(o.Login)).ToList();
            }

            // Find cloud users in suspended status
            if (orders.Any())
            {
                var users = orders.Where(x => x.UserId.HasValue).Select(x => x.UserId.Value).ToArray();
                // if any their orders will not be processed and marked as suspended
                if (users.Any())
                {
                    var suspendedUsersResult = technoCloudModelInterface.GetCloudUsers(new int[] { 2, 3 }, users);

                    if (suspendedUsersResult.Any())
                    {
                        var suspendedUsers = suspendedUsersResult.Select(x => x.ID).ToList();

                        orders.Where(x => x.UserId.HasValue).Where(x => suspendedUsers.Contains(x.UserId.Value)).ToList().ForEach(o =>
                        {
                            technoCloudModelInterface.SetCloudRechargeStatus(o.ItemsID, (int)CloudRechargeStatus.Suspended);
                        });

                        orders = orders.Where(x => x.UserId.HasValue).Where(x => !suspendedUsers.Contains(x.UserId.Value)).ToList();
                    }
                }
            }


            try
            {
                foreach (var order in orders)
                {
                    resultItem = new ActivateCloudOrdersResult.ActivateCloudOrdersResultItem();
                    resultItem.OrderID = order.OrderID;

                    try
                    {
                        var customer = custReadModelInterface.GetCustomer(order.Login, order.CustomerCode.ToString());

                        if (customer == null)
                            throw new Exception(string.Format("Customer for loginid {0} is not available", order.LoginID));

                        var companySettings = GetCompanySettings(order);

                        if (!CloudComputingStatusIsValid(order))
                            throw new Exception(string.Format("CloudComputing Status not valid - {0}", order.CloudStatus));

                        bool isViesValidationValid = !companySettings.CheckVATNumber || ValidateVies(order, customer);

                        if (isViesValidationValid || order.Rephrased)
                        {
                            var cloudStatusValid = CloudComputingStatusIsValid(order);
                            //Check if Cloud user is active
                            if (order.CloudStatus == CloudServiceState.Active)
                            {
                                var cloudComputing = technoCloudReadModelInterface.GetActiveCloudComputing(order.LoginID);
                                var cloudUser = technoCloudModelInterface.GetCloudUserByID(cloudComputing.UserID.Value);
                                cloudStatusValid = cloudUser.Status == CloudUserStatus.Active;
                            }

                            if (cloudStatusValid)
                            {
                                if (!OrderIsDiscarded(order))
                                {
                                    if (OrderMustBeValidatedBeforeProvisioning(order))
                                    {
                                        technoCloudModelInterface.SetCloudRechargeStatus(order.ItemsID, (int)CloudRechargeStatus.ToValidate);
                                        resultItem.Message = "Order must be validated before activation.";
                                    }
                                    else
                                    {
                                        // https://jira.aruba.it/browse/SWPMC-7153
                                        // nel caso di primo ordine forzare lo stato dell'ordine da validare (se nuova chiave ForceOderToValidate = true)
                                        if (IsFirstOrder(order) && FreeCreditVoucher(order) && ForceOderToValidate && order.RechargeStatus != CloudRechargeStatus.Validated)
                                        {
                                            InsertNote(order.CloudComputingID, $"{DateTime.Now} Richiesta validazione primo ordine in quanto il flag ForceOderToValidate è impostato a true");
                                            technoCloudModelInterface.SetCloudRechargeStatus(order.ItemsID, (int)CloudRechargeStatus.ToValidate);
                                        }
                                        else
                                        {
                                            ActivateOrder(order);
                                            resultItem.SendMail = (order.RechargeContext == ReadModel.Enums.CloudRechargeContext.EndUser);
                                            if (order.Rephrased)
                                                resultItem.Message = "Reprashed order was activated.";
                                        }

                                    }
                                }
                                else
                                    resultItem.Message = "Order was discard before operation complete.";
                            }
                            else
                                resultItem.Message = "Cannot recharge: The user does not have an account associated or is not active.";

                            resultItem.Success = true;
                        }
                        else
                        {
                            //We just skipped the order processing in this case so
                            //it is actually a wait and not an error
                            resultItem.Success = true;
                            resultItem.Message = "Vies validation failed";
                            AppendLogFormat(errorMessage, order, resultItem, null);
                        }

                    }
                    catch (Exception e)
                    {
                        resultItem.Success = false;
                        resultItem.Message = e.Message;

                        AppendLogFormat(errorMessage, order, resultItem, e.StackTrace);
                    }
                    finally
                    {
                        Result.ItemsProcessed.Add(resultItem);
                        completeSuccess = completeSuccess && resultItem.Success;
                    }
                }

                if (!completeSuccess)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ORDER_ACTIVATE_FAILED, errorMessage.ToString());
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ORDER_ACTIVATE_INTERNAL_FAILURE, e);
            }
        }

        private bool ValidateVies(CloudRechargeOrder order, CustomerInfo customer)
        {
            string vat = customer.ContactData.VatNumber1;
            string countryCode = customer.ContactData.CountryCode;

            //Skip check if order is made with coupon
            if (order.PaymentsTypeID == IDTIpoPagamentoCredito)
            {
                return true;
            }

            //We are italian or we do not have a VAT, therefore no VIES validation is required
            if (string.IsNullOrEmpty(vat) || countryCode.Equals("IT", StringComparison.InvariantCultureIgnoreCase))
            {
                return true;
            }

            //If the customer is not VAT Free the order has the correct VAT rate and we don't need to check VIES
            if (!customer.IsVatFree.HasValue || (customer.IsVatFree.HasValue && !customer.IsVatFree.Value))
            {
                return true;
            }

            var checkValidated = technoCustReadModelInterface.ValidateVatNumberVIES(countryCode, vat); //Returns null if not found on Technorail...
            if (IsViesValid(checkValidated))
            {
                return true;
            }

            //always do the verification in case
            var cloudViesInfo = technoCloudReadModelInterface.GetViesInfo(order.CloudComputingID);

            //"8,16,24";
            List<int> delaysByTry = new List<int>() { 0 }; //first try is istantaneous
            delaysByTry.AddRange(Parameter.
                ViesDelays.Split(new char[] { ',' })
                .Select(int.Parse));

            if (cloudViesInfo.AttemptNumber >= delaysByTry.Count)
            {
                //Return, flow will skip order
                return false;
            }

            int currentTimeSpan = delaysByTry[cloudViesInfo.AttemptNumber];

            int hoursSinceLastTry = cloudViesInfo.FirstTryDate.HasValue
                ? (int)(DateTime.Now - cloudViesInfo.FirstTryDate.Value).TotalHours
                : int.MaxValue; //so it is walway larger

            if (hoursSinceLastTry > currentTimeSpan)
            {
                checkValidated = technoCustReadModelInterface.ValidateVatNumberVIES(countryCode, vat);

                //update try number and in case it is the first one
                //also the date
                technoCloudModelInterface.UpdateViesAttemps(order.CloudComputingID);

                return IsViesValid(checkValidated);
            }

            return false;
        }

        private bool ActivateOrder(CloudRechargeOrder order)
        {
            CloudServiceOwner cloudOwner = technoCloudReadModelInterface.GetCloudOwner(order.CloudComputingID);
            var companySettings = GetCompanySettings(order);
            int trialProfileID = companySettings.CouponUserProfileTrialProfileID;
            string currency = companySettings.CurrencyEUR;

            CloudUser createdUser = null;

            bool isFirstOrder = IsFirstOrder(order); //The only point u can evaluate that is here! Below CloudComputing became active and is not possible to understand if is a first order or not
            if (isFirstOrder)
            {
                decimal thresholdCredit = order.SMSThreshold ?? companySettings.SmsCreditThresholdEUR;
                int? profile = null;

                //TRIAL profile must be present only for users, resellers do not have that
                if (order.CloudComputingServiceType == CloudComputingServiceType.User && 
                    (order.PaymentsTypeID == IDTIpoPagamentoCredito || order.IDArticoloItems == IDArticolo_ArubaCloudStart || order.IDArticoloItems == IDArticolo_ArubaCloudStartPro))
                {
                    profile = trialProfileID;
                }

                try
                {
                    if (order.CloudComputingServiceType == CloudComputingServiceType.Reseller)
                    {
                        createdUser = Create(order.CloudComputingServiceType, order.Login, thresholdCredit,
                            cloudOwner.CommLanguage, profile, order.ResellerName, order.ResellerTag, currency, order.CompanyID, order.ParentCompanyID);

                        if (createdUser == null)
                        {
                            throw new Exception("Cloud user cannot be created");
                        }

                        //Update companyID into CloudComputing table
                        technoCloudModelInterface.UpdateCompanyID(order.CloudComputingID, createdUser.CompanyID.Value);
                    }
                    else
                    {
                        //Check if cloud user has been already created with the same login and company
                        var alreadyCreatedUsers = technoCloudModelInterface.GetCloudUserByLogin(order.Login, order.CompanyID.Value);
                        var activeUsers = alreadyCreatedUsers.Where(u => u.Status == CloudUserStatus.Active).ToList();

                        if (activeUsers.Any())
                        {
                            if (activeUsers.Count > 1)
                            {
                                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_MULTIPLE_USER_CREATED.AddPar(order.Login, alreadyCreatedUsers.Count));
                            }
                            else
                            {
                                createdUser = activeUsers.First();
                            }
                        }
                        else
                        {
                            createdUser = Create(order.CloudComputingServiceType, order.Login, thresholdCredit,
                                cloudOwner.CommLanguage, profile, order.ResellerName, order.ResellerTag, currency, order.CompanyID, order.ParentCompanyID);

                            if (createdUser == null)
                            {
                                throw new Exception("Cloud user cannot be created");
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    technoCloudModelInterface.SetCloudServiceStatus(order.CloudComputingID, (int)CloudServiceState.ActivationKO);

                    var noteText = string.Format("Activation failed for order {0}. {1}", order.OrderID, e.Message);

                    technoCloudModelInterface.InsertNote(order.CloudComputingID, "CloudComputing", noteText, "aruba\\framework");

                    throw;
                }

                technoCloudModelInterface.SaveUserContacts(createdUser.ID, CloudContactType.Email, cloudOwner.Email, order.ParentCompanyID ?? order.CompanyID);
                technoCloudModelInterface.SaveUserContacts(createdUser.ID, CloudContactType.MobileNumber, cloudOwner.NumeroCellulare, order.ParentCompanyID ?? order.CompanyID);

                //IF companyID does not have a value it will not be changed in the database
                technoCloudModelInterface.SetCloudServiceStatus(order.CloudComputingID, (int)CloudServiceState.Active, createdUser.ID, order.CompanyID,
                    createdUser.Username);

            }
            else
            {
                var cloudComputing = technoCloudReadModelInterface.GetActiveCloudComputing(order.LoginID);
                createdUser = new CloudUser()
                {
                    ID = cloudComputing.UserID.Value,
                    CompanyID = cloudComputing.CompanyID.Value
                };
            }

            //Process recharge
            ProcessOrderRecharge(order, trialProfileID, createdUser, isFirstOrder);

            //Send Email
            SendEmail(order, createdUser, companySettings, isFirstOrder);

            return true;
        }

        private CloudUser Create(CloudComputingServiceType type, string login, decimal? thresholdCredit,
            string language, int? profile, string resellerName, string resellerTag, string currency, int? companyID, int? parentCompanyID)
        {
            switch (type)
            {
                case CloudComputingServiceType.User:
                    if (!companyID.HasValue)
                        throw new Exception("Order does not have a CompanyID, User creation failed");

                    return technoCloudModelInterface.CreateCloudUser(login, thresholdCredit, language, currency, companyID.Value, profile);

                case CloudComputingServiceType.Reseller:
                    if (!parentCompanyID.HasValue)
                        throw new Exception("Order does not have a ParentCompanyID, Reseller creation failed");

                    int resellerPricelistID = technoCloudReadModelInterface.GetDefaultPricelistID(parentCompanyID.Value, currency);

                    return technoCloudModelInterface.CreateCloudReseller(resellerName, resellerTag, thresholdCredit, login, resellerPricelistID, parentCompanyID.Value);
            }
            return null;
        }

        public void ProcessOrderRecharge(CloudRechargeOrder order, int trialProfile, CloudUser createdUser, bool isFirstOrder)
        {
            string rechargeNote;
            var cuponCodes = ConfigurationManager.AppSettings["IgnoreAlreadyUsedCouponCodes"].Split(',');

            if (cuponCodes != null && order.CodiceVoucher != null && cuponCodes.Any(order.CodiceVoucher.Contains))
            {
                rechargeNote = $"ord n. {order.OrderID} (coupon)";
            }
            else if (!string.IsNullOrWhiteSpace(order.CodiceVoucher))
            {
                rechargeNote = $"ord n. {order.OrderID} ({order.CodiceVoucher})";
            }
            else if (order.IDServizioAddebitoAutomatico != null)
            {
                rechargeNote = $"ord n. {order.OrderID} (auto)";
            }
            else if (order.IDArticoloItems == ConfigurationManager.AppSettings["IdArticoloRicaricaConsuntivo"].ToInt())
            {
                rechargeNote = $"ord n. {order.OrderID} (cons)";
            }
            else
            {
                rechargeNote = $"ord n. {order.OrderID}";
            }

            CloudRechargeResult rechargeResult;
            if (order.CloudComputingServiceType == CloudComputingServiceType.User)
            {
                if (!isFirstOrder && order.ParentCompanyID == null) //do not do trial profile for resellers. they do not have that
                {
                    var profileID = technoCloudModelInterface.GetUserProfileID(createdUser.ID, order.CompanyID.Value);

                    if (profileID == trialProfile)
                    {
                        //Deassociate trial profile
                        technoCloudModelInterface.DeassociateProfile(createdUser.ID, trialProfile, order.CompanyID.Value);
                    }
                }
                rechargeResult = technoCloudModelInterface.RechargeCloudUser(createdUser.ID, order.ImportoDaRicaricare, order.CompanyID.Value, order.OrderID, rechargeNote, true);
            }
            else
            {
                rechargeResult = technoCloudModelInterface.RechargeCloudReseller(createdUser.CompanyID.Value, order.ImportoDaRicaricare, order.ParentCompanyID.Value, order.OrderID, rechargeNote, true);
            }

            if (!rechargeResult.Success &&
                rechargeResult.ResultCode != 144)  // order id is already been sent to wsadmin. It may happen in case of a retry. it's ok then
            {
                technoCloudModelInterface.SetCloudRechargeStatus(order.ItemsID, (int)CloudRechargeStatus.ProcessingFailed);
                throw new Exception(string.Format("Cannot recharge: {0}", rechargeResult.Message));
            }

            technoCloudModelInterface.UpsertCloudComputingNotificheCredito(order.CloudComputingID, false, false, false);

            technoCloudModelInterface.ProcessOrderItemAndEvadeRecharge(order.OrderID, order.ItemsID);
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

        private void SendEmail(CloudRechargeOrder order, CloudUser user, CloudCompanySettings companySettings, bool isFirstOrder)
        {
            var tableNameLink = ConfigurationManager.AppSettings["Cloud.TableNameLink"];//  "CloudComputing";

            string techPanelUrl = companySettings.CompanyTechpanelUrl;
            string customerAreaUrl = companySettings.CompanyCustomerAreaUrl;
            string customerCareEmail = companySettings.CustomerCareEmailAddress;
            string emailSignature = companySettings.CompanyEmailSignature;
            string companyCartUrl = companySettings.CompanyCartUrl;
            string companyWebsite = companySettings.CompanyMainWebSite;

            var serviceOwnerData = technoCommReadModelInterface.GetOwnerData(order.CloudComputingID, tableNameLink);
            CloudServiceOwner cloudOwner = technoCloudReadModelInterface.GetCloudOwner(order.CloudComputingID);

            var cloudComputing = technoCloudReadModelInterface.GetCloudComputingByOrderID(order.OrderID);
            var anagrafica = GetAnagrafica(order.CustomerCode);

            if (isFirstOrder)
            {
                bool shouldSendSMS = !CloudConfig.UseClassicAtivationWorkflow
                    && order.CloudComputingServiceType == CloudComputingServiceType.User
                    && !string.IsNullOrEmpty(cloudOwner.NumeroCellulare);

                #region NV2 UserActivation || ResellerActivation

                var recipients = new List<NTF.Recipient>()
                {
                    new NTF.Recipient(anagrafica.Anagrafica.Email,NTF.AddressTypes.Mail)
                };

                var parameters = new List<NTF.Parameter>()
                {
                    new NTF.Parameter("COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                    new NTF.Parameter("P:COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                    new NTF.Parameter("LOGIN", order.Login),
                    new NTF.Parameter("P:LOGIN", order.Login),
                    new NTF.Parameter("USERNAME", user.Username),
                    new NTF.Parameter("CLOUDPASSWORD", user.Password),
                };


                if (order.CloudComputingServiceType == CloudComputingServiceType.Reseller)
                {
                    var businessName = (cloudOwner.IDTipoUtenteInt == (int)ReadModel.STD_TipoUtente.Persona_Fisica) ? cloudOwner.CognomeRs : serviceOwnerData.BusinessName;
                    parameters.AddRange(new[] {
                        new NTF.Parameter("BUSINESSNAME", businessName),
                        new NTF.Parameter("COMPANY_CART_LINK", companyCartUrl) });
                }
                else
                {
                    parameters.AddRange(new[] {
                        new NTF.Parameter("COGNOMEORAGIONESOCIALE", anagrafica.Anagrafica.CognomeRs),
                        new NTF.Parameter("NOME", anagrafica.Anagrafica.Nome),
                        new NTF.Parameter("CLOUDPASSWORDSMS", shouldSendSMS ? 1 : 0),
                        new NTF.Parameter("ORDERID", order.OrderID)});

                }

                var languageIsoCode = anagrafica.DatiAggiuntivi != null ? anagrafica.DatiAggiuntivi.CommLanguage : string.Empty;
                NTF.AdditionalInfo additionalInfo = new NTF.AdditionalInfo()
                {
                    CompanyID = UserContext.CompanyID,
                    CustomerID = order.CustomerCode,
                };
                var customInfo = new
                {
                    CompanyCode = UserContext.CompanyCode
                };
                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.CLOUD,
                    notificationType: order.CloudComputingServiceType == CloudComputingServiceType.Reseller ? NTF.NotificationTypes.ResellerActivation : NTF.NotificationTypes.UserActivation,
                    recipients: recipients,
                parameters: parameters,
                languageIsoCode: languageIsoCode,
                additionalInfo: additionalInfo,
                customInfo: customInfo);
                #endregion

                if (shouldSendSMS && order.CloudComputingServiceType != CloudComputingServiceType.Reseller)
                {
                    SendSmsNotification(cloudOwner.NumeroCellulare, languageIsoCode, parameters, additionalInfo, customInfo);
                }

                //Send mail autorecharge enabled

                if (cloudComputing.EnableAutoRecharge)
                {

                    #region NV2 SetCloudAutoRechargeOK
                    recipients = new List<NTF.Recipient>()
                    {
                        new NTF.Recipient(anagrafica.Anagrafica.Email, NTF.AddressTypes.Mail)
                    };

                    parameters = new List<NTF.Parameter>()
                    {
                        new NTF.Parameter("COGNOMEORAGIONESOCIALE", anagrafica.Anagrafica.CognomeRs),
                        new NTF.Parameter("COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                        new NTF.Parameter("P:COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                        new NTF.Parameter("LOGIN", order.Login),
                        new NTF.Parameter("P:LOGIN:", order.Login),
                        new NTF.Parameter("NOME",anagrafica.Anagrafica.Nome),
                        new NTF.Parameter("USERNAME", user.Username),
                    };

                    NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.CLOUD,
                    notificationType: NTF.NotificationTypes.SetCloudAutoRechargeOK,
                    recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: anagrafica.DatiAggiuntivi != null ? anagrafica.DatiAggiuntivi.CommLanguage : string.Empty,
                    additionalInfo: new NTF.AdditionalInfo()
                    {
                        CompanyID = UserContext.CompanyID,
                        CustomerID = order.CustomerCode,
                        ServiceID = cloudComputing.IDCloudComputing
                    },
                    customInfo: new
                    {
                        CompanyCode = "ARUBA",
                        BrandCode = "Aruba",
                        UserID = user.ID,
                    });
                    #endregion

                }
            }
            else if (order.RechargeContext == ReadModel.Enums.CloudRechargeContext.EndUser)
            {
                if (order.PaymentsTypeID != IDTIpoPagamentoCredito)
                {
                    VoucherDTO.VoucherTemplateInfo templateInfo = new VoucherDTO.VoucherTemplateInfo()
                    {
                        Company = UserContext.CompanyCode,
                        ValidityDate = order.OrderDate.Value,
                        ProductFamilyCodes = new List<string>() { "3" } //hosting
                    };
                    //retrieve voucher code:
                    var response = ExecuteWorkflow("Aruba.Workflow.ArubaWF.Voucher", "Aruba.Workflow.ArubaWF.Voucher.WFVoucher.WFGenerateTemplateVoucher",
                        templateInfo, false);

                    if (response == null)
                        throw new Exception(string.Format("Cannot generate voucher for order {0}: voucher workflow response was null", order.OrderID));

                    if (!response.Success)
                        throw new Exception(string.Format("Cannot generate voucher for order {0}: {1} [{2}]", order.OrderID, response.Error.Message, response.Error.SystemException.Message));

                    //Getting hosting voucher
                    int discountValue = 0;
                    DateTime discountExpireDate = DateTime.MinValue;
                    var template = response.GetResultValue<Voucher.GetVoucherResult>();

                    if (template != null)
                    {
                        discountExpireDate = DateTime.Now;
                        if (template.ValidityRangeRules != null)
                        {
                            template.ValidityRangeRules.ForEach(date =>
                            {
                                if (date.Allow && date.ValidityEndUtc.HasValue)
                                {
                                    if (date.ValidityEndUtc.Value > discountExpireDate)
                                    {
                                        discountExpireDate = date.ValidityEndUtc.Value;
                                    }
                                }
                            });
                        }

                        discountValue = ((int)(template.DiscountValue * 100));
                    }

                    #region NV2 ConfOrdineRicaricaPagato

                    var recipients = new List<NTF.Recipient>()
                    {
                        new NTF.Recipient(cloudOwner.Email,NTF.AddressTypes.Mail)
                    };


                    var parameters = new List<NTF.Parameter>()
                    {
                        new NTF.Parameter("COGNOMEORAGIONESOCIALE", anagrafica.Anagrafica.CognomeRs),
                        new NTF.Parameter("COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                        new NTF.Parameter("P:COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                        new NTF.Parameter("LOGIN", order.Login),
                        new NTF.Parameter("P:LOGIN", order.Login),
                        new NTF.Parameter("NOME",anagrafica.Anagrafica.Nome),
                        new NTF.Parameter("DISCOUNTCODE", (template != null) ? template.Code : ""),
                        new NTF.Parameter("DISCOUNTPERCENTAGE", discountValue.ToString(CultureInfo.InvariantCulture)),
                        new NTF.Parameter("ORDERID", order.OrderID),
                        new NTF.Parameter("VOUCHER_IT", (template != null) ? "True" : ""),
                        new NTF.Parameter("VOUCHERENDDATE", discountExpireDate),
                    };

                    NTF.NotificationsCaller.SendNotification(
                        serviceType: NTF.ServiceTypes.CLOUD,
                        notificationType: NTF.NotificationTypes.ConfOrdineRicaricaPagato,
                        recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: anagrafica.DatiAggiuntivi != null ? anagrafica.DatiAggiuntivi.CommLanguage : string.Empty,
                    additionalInfo: new NTF.AdditionalInfo()
                    {
                        CompanyID = UserContext.CompanyID,
                        CustomerID = order.CustomerCode,
                    },
                    customInfo: new
                    {
                        CompanyCode = UserContext.CompanyCode
                    });
                    #endregion
                }
            }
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
            resultItem.NotificationMessage = result.ResultSuccess?.Message;

            return result;
        }
    }
}
