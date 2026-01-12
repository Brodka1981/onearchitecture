using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;
using Aruba.Technorail.DAL;
using Aruba.Workflow.Operator.CommercialContract;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.Operator
{

    public class OPExpiringContractsAlert : OperationBase<DTO.WFExpiringContractsAlert_Request, RM.WFExpiringContractsAlert_Response, NullWorkflowOperationValidator<DTO.WFExpiringContractsAlert_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPExpiringContractsAlert(DTO.WFExpiringContractsAlert_Request parameter) : base(parameter) { }

        private TECHNO_COMM_ModelInterface technorailModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        
        class internalRecipientAddressData
        {
            public string Email { get; set; }
            public int AddressId { get; set; }
        }

        class CommunicationRecipient
        {
            public string Email { get; set; }
            public int RecipientType { get; set; }
        }

        public override void Run()
        {
            try
            {

                Result = new RM.WFExpiringContractsAlert_Response();

                technorailModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

                List<internalRecipientAddressData> operatorsEmails = new List<internalRecipientAddressData>();
                List<internalRecipientAddressData> sellersEmails = new List<internalRecipientAddressData>();
                List<string> operatorRecipients = new List<string>();
                List<CommunicationRecipient> communicationRecipients = new List<CommunicationRecipient>();

                string defaultSellerEmail = String.IsNullOrWhiteSpace(ConfigurationManager.AppSettings.Get("mail.sales.operator.default")) ? "" : ConfigurationManager.AppSettings.Get("mail.sales.operator.default");
                int daysInAdvanceFrom = 1; //default daysInAdvanceFrom lower limit of day before expiring to consider, ex: expiring from 1 days to 15 days
                int daysInAdvanceTo = 10; //default daysInAdvanceTo upper limit of day before expiring to consider
                
                bool isAutoRenew = false; //default isAutoRenew
                bool sendMailToCustomer = false; //default sendMailToCustomer
                bool sendMailToSellers = false; //default sendMailToSellers
                bool sendMailToOperators = false; //default sendMailToOperators
                bool sendMailSummary = false; //default sendMailSummary
                int minContractDuration = 0;//default minContractDuration
                DateTime today = DateTime.Today;


                if (Parameter.daysInAdvanceTo != null) daysInAdvanceTo = (int)Parameter.daysInAdvanceTo;
                if (Parameter.daysInAdvanceFrom != null) daysInAdvanceFrom = (int)Parameter.daysInAdvanceFrom;
                string notificationTypeName = string.IsNullOrWhiteSpace(Parameter.uniqueContextCode) ? "Expiring" : Parameter.uniqueContextCode.Trim();
                string subfixUniquecontextCode = string.Format("EADay{0}", daysInAdvanceTo.ToString("D3"));

                isAutoRenew = Parameter.isAutoRenew.Equals(true) ? true : false;
                sendMailToCustomer = Parameter.sendMailToCustomer.Equals(true) ? true : false;
                sendMailToSellers = Parameter.sendMailToSellers.Equals(true) ? true : false;
                sendMailToOperators = Parameter.sendMailToOperators.Equals(true) ? true : false;
                sendMailSummary = Parameter.sendMailToSellers.Equals(true) ? true : false;
                minContractDuration = Parameter.minContractDuration.Value;

                var CommContractsOperatorsAddresses = technoCommReadModelInterface.GetCommercialContractOperatorsAddresses(null, null, null, true, true);
                foreach (var AddressesInfo in CommContractsOperatorsAddresses)
                {
                    if (AddressesInfo.IsOperator)
                    {
                        operatorsEmails.Add(new internalRecipientAddressData
                        {
                            Email = AddressesInfo.Email.Trim(),
                            AddressId = AddressesInfo.OperatorAddressId
                        });
                        var opEmailList = AddressesInfo.Email.Trim().Split(';').ToList();
                        foreach (var email in opEmailList)
                        {
                            operatorRecipients.Add(email.Trim());
                        }
                    }

                    if (AddressesInfo.IsSeller)
                    {
                        sellersEmails.Add(new internalRecipientAddressData
                        {
                            Email = AddressesInfo.Email.Trim(),
                            AddressId = AddressesInfo.OperatorAddressId
                        });
                    }
                }

                //  if (sendMailToSellers && (sellersEmails.Count == 0 || string.IsNullOrWhiteSpace(defaultSellerEmail))) //
                if (sendMailToSellers && (sellersEmails.Count == 0 && (notificationTypeName == "ExpIntAuto" || (notificationTypeName != "ExpIntAuto" && string.IsNullOrWhiteSpace(defaultSellerEmail)))))
                {
                    throw new Exception("No seller email");
                }
                if (sendMailToOperators && operatorsEmails.Count == 0) // contractOperator or default
                {
                    throw new Exception("No operator email");
                }

                //Contract that Expiring between daysInAdvanceFrom to daysInAdvanceTo days  
                var dateLowerLimit = today.AddDays(daysInAdvanceFrom); //ex: in Advance from 15 days, mean that it expiring after 15 days 
                var dateUpperLimit = today.AddDays(daysInAdvanceTo); //ex: in Advance to 0 days, mean that it expire today

                if (daysInAdvanceFrom < 0 || daysInAdvanceTo < 0)
                 {
                     throw new Exception("DaysInAdvanceFrom and DaysInAdvanceTo parameters cannot be negative");
                 }

                 if (daysInAdvanceTo < daysInAdvanceFrom)
                 {
                     throw new Exception("DaysInAdvanceTo parameter value must be higher than DaysInAdvanceFrom parameter value");
                 }
                 
                var expiringContracts = technoCommReadModelInterface.GetCommercialContractsExpiring(dateLowerLimit, dateUpperLimit, isAutoRenew,null,false);

                DTO.CommercialContractCommunication communication = new DTO.CommercialContractCommunication();
                /* parametri per NotificationV2 */
                NTF.ServiceTypes serviceType = NTF.ServiceTypes.CommercialContract;
                NTF.NotificationTypes notificationType = getNotificationTypes(notificationTypeName, isAutoRenew, sendMailToCustomer, sendMailToSellers, sendMailToOperators);
                List<NTF.Parameter> ntfParameters = new List<NTF.Parameter>();   /* Parametri della notifica */
                NTF.AdditionalInfo additionalInfo = new NTF.AdditionalInfo();  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                List<NTF.Recipient> recipients = new List<NTF.Recipient>(); /* indirizzo email, numero di telefono o utente notifica push */

                DateTime dataSendUtc = DateTime.UtcNow;
                string languageIsoCode = "it";
                List<string> parametersList = CommercialContractUtilities.GetNotificationParameters(serviceType.ToString(), notificationType.ToString());

                foreach (var contract in expiringContracts)
                {
                    ntfParameters = new List<NTF.Parameter>();                   
                    bool canSendMail = false;
                    bool notificationJustSent = false;
                    string contractCode = contract.ContractCode;
                    string multiOrderID = "";
                    int contractId = technoCommReadModelInterface.GetCommercialContractId(contractCode).Value;
                    int versionId = technoCommReadModelInterface.GetCommercialContractLastContractVersionEvaded(contractCode).Value;
                    int loginId = contract.LoginID;
                    int customerId = contract.CustomerID;
                    DateTime expirationDate = contract.ExpiringDate;
                    int daysToExpiration = (int)((new TimeSpan(expirationDate.Ticks - today.Ticks)).TotalDays);
                    string uniqueContextCode = string.Format("{0}-{1}-{2}-{3}", expirationDate.ToString("yyyyMMdd"), contractId.ToString(), notificationTypeName,subfixUniquecontextCode);
                    decimal monthBillingNoVat = 0;
                    decimal monthDiscount = 0;
                    decimal monthBilling = 0;
                    // read the customer data details
                    var subject = technoCustReadModelInterface.GetSubjectInfo(loginId);
                    string subjectName = subject.Name;
                    string subjectCode = subject.Code;
                    string subjectUsername = subject.Username;
                    // read the contract info
                    RM.CommercialContract contractData = technoCommReadModelInterface.GetCommercialContract(contractId, versionId);

                    int companyId = contractData.CompanyId;
                    int contractRenewDurationMonth = contract.RenewDurationMonth.HasValue ? contract.RenewDurationMonth.Value : contract.ContractDurationMonth.Value;
                    int contractDurationMonth = contract.ContractDurationMonth.Value;

                    string customerRecipient = string.IsNullOrWhiteSpace(contractData.ContractEmail) ? contractData.Customer.Email : contractData.ContractEmail;

                    bool negotiationInProgress = contractData.NegotiationInProgress.Equals(true) ? true : false;
                    int isFlexible = contractData.IsFlexible.Equals(true) ? 1 : 0;
                    List<string> sellerRecipients = new List<string>();
                    int salesOperatorId = contractData.SalesOperatorAddressId.HasValue ? contractData.SalesOperatorAddressId.Value : 0;
                    if (salesOperatorId > 0 )
                    {
                        var listaSellersEmails = (sellersEmails.Where(s => s.AddressId == salesOperatorId)
                                                         .Select(s => s.Email).SingleOrDefault());
                        if (listaSellersEmails != null)
                        {
                            sellerRecipients = listaSellersEmails.Split(';').ToList();
                        }
                        else if (notificationTypeName != "ExpIntAuto")
                        {
                            
                                sellerRecipients.Add(defaultSellerEmail);
                        }
                    }
                    else if (notificationTypeName != "ExpIntAuto")
                    {
                        sellerRecipients.Add(defaultSellerEmail);
                    }

                    //Check if i've to send this notification 
                    if (isAutoRenew)
                    {
                        // RenewDurationMonth > MinContractDuration --> send email
                        canSendMail = (contractRenewDurationMonth > minContractDuration) ? true : false;
                    }
                    else
                    {
                        // ContractDurationMonth > MinContractDuration and negotiationInProgress is false --> send email 
                        canSendMail = (contractDurationMonth > minContractDuration && !negotiationInProgress) ? true : false;
                    }
                    if (canSendMail)
                    {
                        // SET PARAMETER FOR NOTIFICATION
                        additionalInfo.CustomerID = customerId;
                        additionalInfo.CompanyID = companyId;
                        additionalInfo.OrderID = 0.ToString();
                        additionalInfo.ServiceID = 0;
                        additionalInfo.ContractCode = contractCode;
                        additionalInfo.UniqueContextCode = uniqueContextCode;
                        recipients = new List<NTF.Recipient>();
                        communicationRecipients = new List<CommunicationRecipient>();

                        /******************************/
                        /* set all recipients to send notification and check list */
                        if (sendMailToSellers && sellerRecipients.Count > 0)
                        {
                            foreach (var email in sellerRecipients)
                            {
                                recipients.Add(new NTF.Recipient(email.Trim(), NTF.AddressTypes.Mail));
                                communicationRecipients.Add(new CommunicationRecipient
                                {
                                    Email = email.Trim(),
                                    RecipientType = 2
                                });
                            }
                        }
                        if (sendMailToOperators)
                        {
                            foreach (var email in operatorRecipients)
                            {
                                recipients.Add(new NTF.Recipient(email.Trim(), NTF.AddressTypes.Mail));
                                communicationRecipients.Add(new CommunicationRecipient
                                {
                                    Email = email.Trim(),
                                    RecipientType = 1
                                });
                            }
                        }

                        if (sendMailToCustomer)
                        {
                            recipients.Add(new NTF.Recipient(customerRecipient.Trim(), NTF.AddressTypes.Mail));
                            communicationRecipients.Add(new CommunicationRecipient
                            {
                                Email = customerRecipient.Trim(),
                                RecipientType = 0
                            });
                        }
                        /* check if i've some recipients to send notification */
                        if (recipients.Count <= 0)
                            canSendMail = false;
                    }
                    if (canSendMail) { 
                        //Check if i've just send this notification 
                        notificationJustSent = isNotificationJustSent(contractId, serviceType.ToString(), notificationType.ToString(), communicationRecipients, uniqueContextCode, versionId, multiOrderID);
                        //If false send notification
                        if (!notificationJustSent)
                        {
                            /** Set All Parameters **/
                            ntfParameters.Add(new NTF.Parameter("CONTRACTCODE", contractCode));
                            ntfParameters.Add(new NTF.Parameter("EXPIRATIONDATE", expirationDate.ToString("dd/MM/yyyy")));
                            ntfParameters.Add(new NTF.Parameter("NUMEROGIORNI", daysToExpiration));
                            ntfParameters.Add(new NTF.Parameter("RAGIONESOCIALE", subjectName));
                            ntfParameters.Add(new NTF.Parameter("LOGIN", subjectUsername));
                            ntfParameters.Add(new NTF.Parameter("PARTITAIVA", subjectCode));
                            RM.CommercialContractDetail contractDetail = technoCommReadModelInterface.GetCommercialContractDetail(contractCode, versionId);
                            var sb = new StringBuilder();
                            sb.Append("<table style=\"width:100%;\">");

                            foreach (RM.CommercialContractServiceDetail service in contractDetail.Services)
                            {
                                sb.Append("<tr><td colspan=3 style=\"text-align:left; \"><b>" + service.Description + "</b></td></tr>");
                                sb.Append("<tr>");
                                sb.Append("<td style=\"text-align:left\">&nbsp;</td>");
                                sb.Append("<td style=\"text-align:left\"><b>Articolo</b></td>");
                                sb.Append("<td style =\"text-align:right;white-space: nowrap;\"><b>Qta</b></td>");
                                sb.Append("</tr>");

                                /*  calcolare il totale */
                                monthBilling += service.PriceMonthly.GetValueOrDefault(0);
                                /* impostare la testata */
                                List<RM.CommercialContractServiceItemDetail> serviceItems = new List<RM.CommercialContractServiceItemDetail>(service.ServiceItems);

                                foreach (RM.CommercialContractServiceItemDetail serviceItem in serviceItems)
                                {
                                    if (serviceItem.IsDiscountArticle)
                                    {
                                        monthDiscount +=serviceItem.PriceMonthly.GetValueOrDefault(0);
                                    }
                                    else /* i need to show the all the articles but not the discount items*/ 
                                    {
                                        int quantity = (serviceItem.IsBaseConfig && serviceItem.EvadedQuantity == 0) ? serviceItem.Quantity : serviceItem.EvadedQuantity;

                                        sb.Append("<tr>");
                                        sb.AppendFormat("<td>&nbsp;</td>");
                                        sb.AppendFormat("<td>{0}</td>", serviceItem.Description);
                                        sb.AppendFormat("<td style =\"text-align:right\">{0}</td>", quantity);
                                        sb.Append("</tr>");
                                    }
                                }
                                sb.Append("<tr><td colspan=3>&nbsp;</td></tr>");
                            }

                            sb.Append("</table>");

                            monthBillingNoVat = monthBilling - monthDiscount;
                        
                            decimal monthBillingNoVatRounded = decimal.Round(monthBillingNoVat, 2);
                            string strMonthBillingNoVat = String.Format("{0:N2}", monthBillingNoVat);

                            ntfParameters.Add(new NTF.Parameter("ISFLEXIBLE", isFlexible));
                            ntfParameters.Add(new NTF.Parameter("SERVICESDETAILS", sb.ToString()));
                            ntfParameters.Add(new NTF.Parameter("MONTHBILLINGNOVAT", strMonthBillingNoVat));
                            /*** End Set Parameters*/
                            /*****************/
                            communication.CommContractsId = contractId;
                            communication.CustomerId = customerId;
                            communication.LoginId = loginId;
                            communication.LanguageISOCode = languageIsoCode;
                            communication.ServiceTypeCode = serviceType.ToString();
                            communication.NotificationTypeCode = notificationType.ToString();
                            communication.CommunicationDataOnUtc = dataSendUtc;
                            communication.UniqueContextCode = uniqueContextCode;
                            communication.CommContractsVersionID = versionId;
                            communication.MultiOrdersID = multiOrderID.Trim();
                            /*****************/
                            var parToNotify = CommercialContractUtilities.normalizeNotificationParameters(ntfParameters, parametersList);
                            NTF.NotificationsCaller.SendNotification(
                                serviceType,
                                notificationType,
                                recipients: recipients,
                                parameters: parToNotify,  /* Parametri della notifica */
                                languageIsoCode: languageIsoCode,  /* lingua del template */
                                additionalInfo: additionalInfo,  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                                customInfo: null    /* oggetto generico con info non previste negli AdditionalInfo (opzionale) */
                                );

                            /* save commcontractscommunications for each email in email list */
                            foreach (CommunicationRecipient communicationRecipient in communicationRecipients)
                            {
                                communication.Recipient = communicationRecipient.Email;
                                communication.RecipientType = communicationRecipient.RecipientType;
                                int communicationId = technorailModelInterface.InsertCommContractsCommunications(communication.CommContractsId, communication.CustomerId, communication.LoginId, communication.LanguageISOCode, communication.ServiceTypeCode, communication.NotificationTypeCode, communication.Recipient, communication.Subject, communication.Content, communication.CommunicationDataOnUtc, communication.UniqueContextCode, communication.CommContractsVersionID, communication.MultiOrdersID, communication.RecipientType);
                            }
                            /*****************************************/

                            Result.ContractsProcessed.Add(new RM.WFExpiringContractsAlert_Response_ContractProcessed()
                            {
                                ContractCode = contract.ContractCode,
                                IsAutoRenew = contract.IsAutoRenew,
                                ExpiringDate = contract.ExpiringDate,
                                SentMail = true,
                                SentMailToCustomer = (sendMailToCustomer && !String.IsNullOrWhiteSpace(customerRecipient) ? true : false),
                                SentMailToSeller = (sendMailToSellers && sellerRecipients.Count > 0 ? true : false),
                                SentMailToOperators = (sendMailToOperators && operatorRecipients.Count > 0 ? true : false),
                                NotificationJustSent = notificationJustSent,
                                Error = ""
                            });
                        } /* !notificationJustSent*/
                        else // already sent
                        {
                            Result.ContractsProcessed.Add(new RM.WFExpiringContractsAlert_Response_ContractProcessed()
                            {
                                ContractCode = contract.ContractCode,
                                IsAutoRenew = contract.IsAutoRenew,
                                ExpiringDate = contract.ExpiringDate,
                                SentMail = false,
                                SentMailToCustomer = sendMailToCustomer,
                                SentMailToSeller = sendMailToSellers,
                                SentMailToOperators = sendMailToOperators,
                                NotificationJustSent = notificationJustSent,
                                Error = ""
                            });
                        }
                    }
                    else //cant' send mail
                    {
                        Result.ContractsProcessed.Add(new RM.WFExpiringContractsAlert_Response_ContractProcessed()
                        {
                            ContractCode = contract.ContractCode,
                            IsAutoRenew = contract.IsAutoRenew,
                            ExpiringDate = contract.ExpiringDate,
                            SentMail = false,
                            SentMailToCustomer = sendMailToCustomer,
                            SentMailToSeller = sendMailToSellers,
                            SentMailToOperators = sendMailToOperators,
                            NotificationJustSent = notificationJustSent,
                            Error = ""
                        });
                    }
                } //foreach
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_EXPIRINGCONTRACTSALERT_FAILED, e))
                {
                    SystemException = e
                };
            }
        }

       
        private bool isNotificationJustSent(int commContractsID, string serviceTypeCode, string notificationTypeCode, List<CommunicationRecipient> listRecipients, string uniqueContextCode, int commContractsVersionID, string multiOrdersID)
        {    //Check if a notification email for this contract were already sent,
             //(so check if exists a saved notification on CommContractsCommunications one row whith the same Key:
             // commContractsID, serviceTypeCode, notificationTypeCode, uniqueContextCode, commContractsVersionID, multiOrdersID
             //If a notif email for contract is just sent I've at least one row:

            bool isSent = false;
            technoCommReadModelInterface= new TECHNO_COMM_ReadModelInterface(UserContext);
            var notification = technoCommReadModelInterface.GetCommercialContractCommunicationsDelivered(null, commContractsID, null, null, null, serviceTypeCode, notificationTypeCode, null, uniqueContextCode, null, commContractsVersionID, multiOrdersID, null);
            
            if (notification.Count> 0)
            {
                var notifications = notification.Where(x => x.DeliveryFailed == true).ToList();
                if (notifications.Count ==0)
                {
                    isSent = true;
                }
                // else parzialmente inviate   invio solo alle mancanti ver 2                 
            }
            else
            {
                isSent = false;
            }
            return isSent;

        }

        private NTF.NotificationTypes getNotificationTypes(string typeName, bool isAutoRenew, bool sendMailToCustomer, bool sendMailToSellers, bool sendMailToOperators)
        {
            NTF.NotificationTypes notificationTypes = null;

            var notificationTypeName = String.Concat(typeName, (sendMailToCustomer ? "_Cust" : (sendMailToSellers ? "_Sell" : (sendMailToOperators ? "_Oper" : ""))));

            switch (notificationTypeName)
            {
                case "ExpIntAuto_Sell": // Auto Renew Contract
                    notificationTypes = NTF.NotificationTypes.CommercialContractsAutoRenewExpirationInternal;
                    break;
                case "ExpCustServToDisable_Cust": 
                case "ExpCustServToDisable_Oper":
                    notificationTypes = NTF.NotificationTypes.CommercialContractsExpiringCustomer_ServToDisable;
                    break;
                case "ExpCust_Cust":
                    notificationTypes = NTF.NotificationTypes.CommercialContractsExpirationCustomer;
                    break;
                case "ExpInt_Sell":
                case "ExpInt_Oper":
                    notificationTypes = NTF.NotificationTypes.CommercialContractsExpirationInternal;
                    break;
                default:
                    notificationTypes = isAutoRenew ? NTF.NotificationTypes.CommercialContractsAutoRenewExpirationInternal : NTF.NotificationTypes.CommercialContractsExpirationInternal;
                    break;
            }
            return notificationTypes;
        }
     
        private RM.CustomerInfoContactData GetAnagraficaDetails(int customerId)
        {
            var customerData = new RM.CustomerInfoContactData();
            ArubaTechnorailDAL techdal = new ArubaTechnorailDAL();
            using (var context = techdal.ArubaTechnorailContext)
            {
                //Recupero dati anagrafici
                var usp_GetAnagraficaDetails = context.USP_GetAnagraficaDetails(customerId).ToList();

                //Recupero dati anagrafici
                if (usp_GetAnagraficaDetails.Count() > 0)
                {
                    customerData.FirstName = usp_GetAnagraficaDetails.Select(a => a.Nome).SingleOrDefault();
                    customerData.LastName = usp_GetAnagraficaDetails.Select(a => a.CognomeRs).SingleOrDefault();
                    customerData.StreetAddress = usp_GetAnagraficaDetails.Select(a => a.Indirizzo).SingleOrDefault();
                    customerData.City = usp_GetAnagraficaDetails.Select(a => a.Comune).SingleOrDefault();
                    customerData.Province = usp_GetAnagraficaDetails.Select(a => a.Pr).SingleOrDefault();
                    customerData.VatNumber1 = usp_GetAnagraficaDetails.Select(a => a.PartitaIva).SingleOrDefault();
                    customerData.FiscalCode = usp_GetAnagraficaDetails.Select(a => a.CodiceFiscale).SingleOrDefault();
                    customerData.ZipCode = usp_GetAnagraficaDetails.Select(a => a.Cap).SingleOrDefault();
                    customerData.PhoneNumber = new Business.ReadModel.PhoneNumber() { Number = usp_GetAnagraficaDetails.Select(a => a.Tel).SingleOrDefault() };
                    customerData.FaxNumber = new Business.ReadModel.PhoneNumber() { Number = usp_GetAnagraficaDetails.Select(a => a.Fax).SingleOrDefault() };
                    customerData.Email = usp_GetAnagraficaDetails.Select(a => a.Email).SingleOrDefault();
                }
                else
                    throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_GET_CST_DATA);
            }

            return customerData;
        }


        public override void Reverse()
        {

        }
    }
}