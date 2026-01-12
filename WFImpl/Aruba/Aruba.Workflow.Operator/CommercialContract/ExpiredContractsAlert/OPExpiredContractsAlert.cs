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
using DTONTF = Aruba.Business.Notifications.Model.DTO;
using RM_NTF = Aruba.Business.Notifications.Model.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.WebApi.Client;

namespace Aruba.Workflow.Operator
{

    public class OPExpiredContractsAlert : OperationBase<DTO.WFExpiredContractsAlert_Request, RM.WFExpiredContractsAlert_Response, NullWorkflowOperationValidator<DTO.WFExpiredContractsAlert_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPExpiredContractsAlert(DTO.WFExpiredContractsAlert_Request parameter) : base(parameter) { }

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
                Result = new RM.WFExpiredContractsAlert_Response();

                technorailModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);


                List<internalRecipientAddressData> operatorsEmails = new List<internalRecipientAddressData>();
                List<internalRecipientAddressData> sellersEmails = new List<internalRecipientAddressData>();
                List<string> operatorRecipients = new List<string>();
                List<CommunicationRecipient> communicationRecipients = new List<CommunicationRecipient>();
                
                string defaultSellerEmail = String.IsNullOrWhiteSpace(ConfigurationManager.AppSettings.Get("mail.sales.operator.default")) ? "" : ConfigurationManager.AppSettings.Get("mail.sales.operator.default");
                int expiredFromDays = 0; //lower limit of day after expiring to consider, ex:  expired from 0 days to 15 days
                int expiredToDays = 0; //upper limit of day after expiring to consider

                bool isAutoRenew = false; //default isAutoRenew=false 
                bool sendMailToCustomer = false; //default sendMailToCustomer
                bool sendMailToSellers = false; //default sendMailToSellers
                bool sendMailToOperators = false; //default sendMailToOperators

               // string notificationTypesName = "CommercialContractsExpiredInternal_ServToDisable";//default notificationTypesName
                DateTime today = DateTime.Today;

                if (Parameter.ExpiredFromDays != null) expiredFromDays = (int)Parameter.ExpiredFromDays;
                if (Parameter.ExpiredToDays != null) expiredToDays = (int)Parameter.ExpiredToDays;
                

                string notificationTypeName = string.IsNullOrWhiteSpace(Parameter.uniqueContextCode) ? "Expired" : Parameter.uniqueContextCode.Trim();
                string subfixUniquecontextCode = string.Format("EADay{0}", expiredFromDays.ToString("D3"));
                //isAutoRenew = Parameter.isAutoRenew.Equals(true) ? true : false;
                sendMailToCustomer = Parameter.sendMailToCustomer.Equals(true) ? true : false;
                sendMailToSellers = Parameter.sendMailToSellers.Equals(true) ? true : false;
                sendMailToOperators = Parameter.sendMailToOperators.Equals(true) ? true : false;
                


                if (expiredToDays < 0 || expiredFromDays < 0)
                {
                    throw new Exception("ExpiredFromDays and ExpiredToDays parameters cannot be negative");
                }

                if (expiredToDays < expiredFromDays)
                {
                    throw new Exception("ExpiredFromDays parameter value must be higher than ExpiredToDays parameter value");
                }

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
                if (sendMailToSellers && (sellersEmails.Count == 0 || string.IsNullOrWhiteSpace(defaultSellerEmail))) //
                {
                    throw new Exception("No seller email");
                }
                if (sendMailToOperators && operatorsEmails.Count == 0) // contractOperator or default
                {
                    throw new Exception("No operator email");
                }

                var dateFrom = DateTime.Now.AddDays(-expiredToDays);//ex: expired to 15 days, mean that it expired 15 days ago
                var dateTo = DateTime.Now.AddDays(-expiredFromDays);//ex: expired from 0 days, mean that it expired today

                var expiringContracts = technoCommReadModelInterface.GetCommercialContractsExpired(dateFrom, dateTo, isAutoRenew, includePrepared: false);

                DTO.CommercialContractCommunication communication = new DTO.CommercialContractCommunication();
                /* parametri per NotificationV2 */
                NTF.ServiceTypes serviceType = NTF.ServiceTypes.CommercialContract;
                NTF.NotificationTypes notificationType = getNotificationTypes(notificationTypeName, sendMailToCustomer, sendMailToSellers,sendMailToOperators);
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
                    int daysToExpiration = (int)((new TimeSpan(today.Ticks - expirationDate.Ticks)).TotalDays);
                    string uniqueContextCode = string.Format("{0}-{1}-{2}-{3}", expirationDate.ToString("yyyyMMdd"), contractId.ToString(), notificationTypeName,subfixUniquecontextCode);
                    // read the customer data details
                    var subject = technoCustReadModelInterface.GetSubjectInfo(loginId);
                    string subjectName = subject.Name;
                    string subjectCode = subject.Code;
                    string subjectUsername = subject.Username;
                    // read the contract info
                    RM.CommercialContract contractData = technoCommReadModelInterface.GetCommercialContract(contractId, versionId);

                    int companyId = contractData.CompanyId;
                    
                    string customerRecipient = string.IsNullOrWhiteSpace(contractData.ContractEmail) ? contractData.Customer.Email : contractData.ContractEmail;

                    bool negotiationInProgress = contractData.NegotiationInProgress.Equals(true) ? true : false;
                    int isFlexible = contractData.IsFlexible.Equals(true) ? 1 : 0;
                    List<string> sellerRecipients = new List<string>();
                    int salesOperatorId = contractData.SalesOperatorAddressId.HasValue ? contractData.SalesOperatorAddressId.Value : 0;

                    if (salesOperatorId > 0)
                    {
                        var listaSellersEmails = (sellersEmails.Where(s => s.AddressId == salesOperatorId)
                                                         .Select(s => s.Email).SingleOrDefault());
                        if (listaSellersEmails != null)
                        {
                            sellerRecipients = listaSellersEmails.Split(';').ToList();
                        }
                        else
                        {
                            sellerRecipients.Add(defaultSellerEmail);
                        }
                    }
                    else
                    {
                        sellerRecipients.Add(defaultSellerEmail);
                    }

                    //Check if i've to send this notification 
                    //if i've a Negotiation in Progress not send email
                    canSendMail = !negotiationInProgress ? true : false;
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
                        if (sendMailToSellers)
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


                        notificationJustSent = IsNotificationJustSent(contractId, serviceType.ToString(), notificationType.ToString(), communicationRecipients, uniqueContextCode, versionId, multiOrderID);
                        //If false send notification
                        if (!notificationJustSent)
                        {
                            ntfParameters.Add(new NTF.Parameter("CONTRACTCODE", contractCode));
                            ntfParameters.Add(new NTF.Parameter("EXPIRATIONDATE", expirationDate.ToString("dd/MM/yyyy")));
                            ntfParameters.Add(new NTF.Parameter("DAYS", daysToExpiration));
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

                                /* impostare la testata */
                                List<RM.CommercialContractServiceItemDetail> serviceItems = new List<RM.CommercialContractServiceItemDetail>(service.ServiceItems);

                                foreach (RM.CommercialContractServiceItemDetail serviceItem in serviceItems)
                                {
                                    if (!serviceItem.IsDiscountArticle) /* i need to show the all the articles but not the discount items*/
                                    {
                                        int quantity = (serviceItem.IsBaseConfig && serviceItem.EvadedQuantity== 0) ?  serviceItem.Quantity : serviceItem.EvadedQuantity;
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
                            ntfParameters.Add(new NTF.Parameter("ISFLEXIBLE", isFlexible));
                            ntfParameters.Add(new NTF.Parameter("SERVICESDETAILS", sb.ToString()));

                        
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
                        Result.ContractsProcessed.Add(new RM.WFExpiredContractsAlert_Response_ContractProcessed()
                        {
                            ContractCode = contract.ContractCode,
                            IsAutoRenew = contract.IsAutoRenew,
                            ExpiringDate = contract.ExpiringDate,
                            SentMail = true,
                            SentMailToCustomer =sendMailToCustomer,
                            SentMailToSeller=sendMailToSellers,
                            SentMailToOperators=sendMailToOperators,
                            NotificationJustSent = notificationJustSent,
                            Error = ""
                        });

                        }/* !notificationJustSent*/
                        else // already sent
                        {
                            Result.ContractsProcessed.Add(new RM.WFExpiredContractsAlert_Response_ContractProcessed()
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
                        Result.ContractsProcessed.Add(new RM.WFExpiredContractsAlert_Response_ContractProcessed()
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
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_EXPIREDCONTRACTSALERT_FAILED, e))
                {
                    SystemException = e
                };
            }
        }


       /* private void SendMails(DTO.Enums.NotificationType notificationType, List<string> emails, DTO.PostNotificationEvent postNotificationEvent)
        {
            string wF_Assembly = "Aruba.Workflow.ArubaWF";
            string wF_Class = "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent";

            var deliveryData = new List<DTO.PostDeliveryData>();
            foreach (var email in emails)
            {
                deliveryData.Add(new DTO.PostDeliveryData() { ID = Guid.NewGuid(), Recipient = email, ChannelID = 1 });
            }
            postNotificationEvent.NotificationTypeID = (int)notificationType;
            postNotificationEvent.DeliveryData = deliveryData;
            base.ExecuteWorkflowAsync<DTO.PostNotificationEvent>(wF_Assembly, wF_Class, postNotificationEvent);

        }
        */
        //Check if a notification email for this contract were already sent,
        //(so check if exists in NotificationEvent one row whith the same:
        //ContractCode+UniqueContextCode+NotificationType
        private bool IsNotificationJustSent(int commContractsID, string serviceTypeCode, string notificationTypeCode, List<CommunicationRecipient> listRecipients, string uniqueContextCode, int commContractsVersionID, string multiOrdersID)
        {

            bool isSent = false;
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var notification = technoCommReadModelInterface.GetCommercialContractCommunicationsDelivered(null, commContractsID, null, null, null, serviceTypeCode, notificationTypeCode, null, uniqueContextCode, null, commContractsVersionID, multiOrdersID, null);

            if (notification.Count > 0)
            {
                var notifications = notification.Where(x => x.DeliveryFailed == true).ToList();
                if (notifications.Count == 0)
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
        
        /* private bool IsNotificationJustSent(RM.CommercialContractExpiredInfo contract, string uniqueContextCode, DTO.Enums.NotificationType notificationType)
       {
           if (uniqueContextCode == "")
           {
               return false;
           }
           var readModel = new NOTF_ReadModelInterface(UserContext);

           // to avoid sending duplicated notifications for current contract expiration

           // we retrieve last expiration notification for this contract (based on ContractCode, NotificationType and UniqueContextCode)
           var notifications = readModel.GetNotificationEvents(
               (int)notificationType,
               null, null, null, false, false, "NotifiedOnUtc", "desc", 1, 1,
               contract.ContractCode, uniqueContextCode);

           // and then we check if last notification was sent after current contract expiration
           // if yes, then it means that we've already sent notification for this expiration
           // if no, then it means that last notification was sent for one of the previous contract expirations
           // if no previous notifications are present then it means that this is first expiration of that contract and we didn't send notification about it yet
           return notifications.TotRec > 0 && notifications.NotificationEvents.First().NotifiedOnUtc.ToLocalTime().Date >= contract.ExpiringDate.Date;
       }
       */

        private NTF.NotificationTypes getNotificationTypes(string typeName, bool sendMailToCustomer, bool sendMailToSellers, bool sendMailToOperators)
        {
            NTF.NotificationTypes notificationTypes = null;

            var notificationTypeName = String.Concat(typeName, (sendMailToCustomer ? "_Cust" : (sendMailToSellers ? "_Sell":(sendMailToOperators?"_Oper":""))));
            
            switch (notificationTypeName)
            {
                case "ServToDisable_Cust":
                    notificationTypes = NTF.NotificationTypes.CommercialContractsExpiredCustomer_ServToDisable;
                    break;
                case "ServToDisable_Sell":
                case "ServToDisable_Oper":
                    notificationTypes = NTF.NotificationTypes.CommercialContractsExpiredInternal_ServToDisable;
                    break;
                case "ServToDelete_Cust":
                case "ServToDelete_Sell":
                case "ServToDelete_Oper":
                    notificationTypes = NTF.NotificationTypes.CommercialContractsExpiredInternal_ServToDelete;
                    break;
                case "CustToDelete_Cust":
                case "CustToDelete_Sell":
                case "CustToDelete_Oper":
                    notificationTypes = NTF.NotificationTypes.CommercialContractsExpiredInternal_CustToDelete;
                    break;
                default:
                    notificationTypes = NTF.NotificationTypes.CommercialContractsExpiredCustomer_ServToDisable;
                    break;
            }
            return notificationTypes;
        }
        public override void Reverse()
        {

        }
    }
}
