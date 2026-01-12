using System;
using System.Collections.Generic;
using System.Collections;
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
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Operator
{
   public class OPExpiringContractsAlertSummary: OperationBase<DTO.WFExpiringContractsAlertSummary_Request,RM.WFExpiringContractsAlertSummary_Response,NullWorkflowOperationValidator<DTO.WFExpiringContractsAlertSummary_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }
        public OPExpiringContractsAlertSummary(DTO.WFExpiringContractsAlertSummary_Request parameter) : base(parameter) { }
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
        class ContractSummary
        {
            public int ContractSalesOperatorID { get; set; }
            public string ContractSalesOperator { get; set; }
            public string ContractCode { get; set; }
            public DateTime ExpirationDate { get; set; }
            public int DaysToExpiration { get; set;}
            public decimal MonthBillingNoVat { get; set; }
            public string CustomerLogin { get; set; }
            public string CustomerPIVA { get; set; }
            public string CustomerName { get; set; }
            public int CommContractsId { get; set; }
            public int CustomerId { get; set; }
            public int CustomerLoginId { get; set; }
            public string UniqueContextCode { get; set; } 
            public int CommContractsVersionID { get; set; } 
            public string MultiOrdersID { get; set; } 
            public bool CanSendMail { get; set; }
            public bool NotificationJustSent { get; set; }
        }
        public override void Run()
        {
            try
            {

                Result = new RM.WFExpiringContractsAlertSummary_Response();

                technorailModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

                List<internalRecipientAddressData> sellersEmails = new List<internalRecipientAddressData>();
                List<CommunicationRecipient> communicationRecipients = new List<CommunicationRecipient>();

                string defaultSellerEmail = String.IsNullOrWhiteSpace(ConfigurationManager.AppSettings.Get("mail.sales.operator.default")) ? "" : ConfigurationManager.AppSettings.Get("mail.sales.operator.default");
                int daysInAdvanceFrom = 1; //default daysInAdvanceFrom lower limit of day before expiring to consider, ex: expiring from 1 days to 15 days
                int daysInAdvanceTo = 10; //default daysInAdvanceTo upper limit of day before expiring to consider

                bool isAutoRenew = false; //default isAutoRenew
                int minContractDuration = 0;//default minContractDuration
                DateTime today = DateTime.Today;


                if (Parameter.daysInAdvanceTo != null) daysInAdvanceTo = (int)Parameter.daysInAdvanceTo;
                if (Parameter.daysInAdvanceFrom != null) daysInAdvanceFrom = (int)Parameter.daysInAdvanceFrom;
                string notificationTypeName = string.IsNullOrWhiteSpace(Parameter.uniqueContextCode) ? "ExpSum" : Parameter.uniqueContextCode.Trim();
                string subfixUniquecontextCode = string.Format("EASumDay{0}", daysInAdvanceTo.ToString("D3"));

                isAutoRenew = Parameter.isAutoRenew.Equals(true) ? true : false;
                minContractDuration = Parameter.minContractDuration.Value;

                var CommContractsOperatorsAddresses = technoCommReadModelInterface.GetCommercialContractOperatorsAddresses(null, null, null, null, true);
                foreach (var AddressesInfo in CommContractsOperatorsAddresses)
                {
                    if (AddressesInfo.IsSeller)
                    {
                        sellersEmails.Add(new internalRecipientAddressData
                        {
                            Email = AddressesInfo.Email.Trim(),
                            AddressId = AddressesInfo.OperatorAddressId
                        });
                    }
                }
                if (string.IsNullOrWhiteSpace(defaultSellerEmail))
                {
                    throw new Exception("No seller email");
                }

                if (daysInAdvanceFrom < 0 || daysInAdvanceTo < 0)
                {
                    throw new Exception("DaysInAdvanceFrom and DaysInAdvanceTo parameters cannot be negative");
                }

                if (daysInAdvanceTo < daysInAdvanceFrom)
                {
                    throw new Exception("DaysInAdvanceTo parameter value must be higher than DaysInAdvanceFrom parameter value");
                }

                //Contract that Expiring between daysInAdvanceFrom to daysInAdvanceTo days  
                var dateLowerLimit = today.AddDays(daysInAdvanceFrom); //ex: in Advance from 15 days, mean that it expiring after 15 days 
                var dateUpperLimit = today.AddDays(daysInAdvanceTo); //ex: in Advance to 0 days, mean that it expire today

                string uniqueContextCode = string.Format("{0}-{1}-{2}-{3}", notificationTypeName, subfixUniquecontextCode, dateLowerLimit.ToString("yyyyMMdd"), dateUpperLimit.ToString("yyyyMMdd"));
                var expiringContracts = technoCommReadModelInterface.GetCommercialContractsExpiring(dateLowerLimit, dateUpperLimit, isAutoRenew,null,false);

                DTO.CommercialContractCommunication communication = new DTO.CommercialContractCommunication();
                /* parametri per NotificationV2 */
                NTF.ServiceTypes serviceType = NTF.ServiceTypes.CommercialContract;
                NTF.NotificationTypes notificationType = getNotificationTypes(notificationTypeName, isAutoRenew);
                List<NTF.Parameter> ntfParameters = new List<NTF.Parameter>();   /* Parametri della notifica */
                NTF.AdditionalInfo additionalInfo = new NTF.AdditionalInfo();  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                List<NTF.Recipient> recipients = new List<NTF.Recipient>(); /* indirizzo email, numero di telefono o utente notifica push */
                DateTime dataSendUtc = DateTime.UtcNow;
                string languageIsoCode = "it";
                List<string> parametersList = CommercialContractUtilities.GetNotificationParameters(serviceType.ToString(), notificationType.ToString());
                List<ContractSummary> listContractProcessed = new List<ContractSummary>();
                List<ContractSummary> listContractSummary = new List<ContractSummary>();
                ntfParameters = new List<NTF.Parameter>();
                // SET PARAMETER FOR NOTIFICATION
                additionalInfo.CustomerID = 0;
                additionalInfo.CompanyID = 0;
                additionalInfo.OrderID = 0.ToString();
                additionalInfo.ServiceID = 0;
                additionalInfo.ContractCode = "";
                additionalInfo.UniqueContextCode = uniqueContextCode;
                /* set all recipients to send notification and check list */
                recipients.Add(new NTF.Recipient(defaultSellerEmail.Trim(), NTF.AddressTypes.Mail));
                communicationRecipients.Add(new CommunicationRecipient { Email = defaultSellerEmail.Trim(), RecipientType = 2 });

                //bool canSendMail = false;
                //bool notificationJustSent = false;

                foreach (var contract in expiringContracts)
                {
                    ContractSummary CSItem = new ContractSummary();
                    CSItem.ContractCode = contract.ContractCode;
                    CSItem.CommContractsId = technoCommReadModelInterface.GetCommercialContractId(CSItem.ContractCode).Value;
                    CSItem.CommContractsVersionID = technoCommReadModelInterface.GetCommercialContractLastContractVersionEvaded(CSItem.ContractCode).Value;
                    CSItem.CustomerId = contract.CustomerID; 
                    CSItem.CustomerLoginId = contract.LoginID;
                    CSItem.ExpirationDate = contract.ExpiringDate;
                    CSItem.DaysToExpiration = (int)((new TimeSpan(CSItem.ExpirationDate.Ticks - today.Ticks)).TotalDays);
                    CSItem.UniqueContextCode = uniqueContextCode;
                    CSItem.MultiOrdersID = "";
                    CSItem.MonthBillingNoVat = 0;
                    CSItem.CanSendMail = false;
                    CSItem.NotificationJustSent = false;
                    
                    decimal monthDiscount = 0;
                    decimal monthBilling = 0;
                    // read the customer data details
                    var subject = technoCustReadModelInterface.GetSubjectInfo(CSItem.CustomerLoginId);
                    CSItem.CustomerPIVA = subject.Code;
                    CSItem.CustomerName = subject.Name;
                    CSItem.CustomerLogin = subject.Username;
                    // read the contract info
                    RM.CommercialContract contractData = technoCommReadModelInterface.GetCommercialContract(CSItem.CommContractsId, CSItem.CommContractsVersionID);
                    
                    int companyId = contractData.CompanyId;
                    int contractRenewDurationMonth = contract.RenewDurationMonth.HasValue ? contract.RenewDurationMonth.Value : contract.ContractDurationMonth.Value;
                    int contractDurationMonth = contract.ContractDurationMonth.Value;

                    string customerRecipient = string.IsNullOrWhiteSpace(contractData.ContractEmail) ? contractData.Customer.Email : contractData.ContractEmail;
                    bool negotiationInProgress = contractData.NegotiationInProgress.Equals(true) ? true : false;

                    CSItem.ContractSalesOperatorID  = contractData.SalesOperatorAddressId.HasValue ? contractData.SalesOperatorAddressId.Value : 0;
                    List<string> sellerRecipients = GetSalesOperatorAddress(CSItem.ContractSalesOperatorID, sellersEmails);
                    CSItem.ContractSalesOperator = (sellerRecipients.Count > 0 ? string.Join(";", sellerRecipients) : "");


                    //Check if i've to send this notification 
                    if (isAutoRenew)
                    {
                        // RenewDurationMonth > MinContractDuration --> send email
                        CSItem.CanSendMail = (contractRenewDurationMonth > minContractDuration) ? true : false;
                    }
                    else
                    {
                        // ContractDurationMonth > MinContractDuration and negotiationInProgress is false --> send email 
                        CSItem.CanSendMail = (contractDurationMonth > minContractDuration && !negotiationInProgress) ? true : false;
                    }
                    if (CSItem.CanSendMail)
                    {
                        //Check if i've just send this notification 
                        CSItem.NotificationJustSent = isNotificationJustSent(CSItem.CommContractsId, serviceType.ToString(), notificationType.ToString(), communicationRecipients,CSItem.UniqueContextCode,CSItem.CommContractsVersionID, CSItem.MultiOrdersID);

                        //If false send notification
                        if (!CSItem.NotificationJustSent)
                        {
                            RM.CommercialContractDetail contractDetail = technoCommReadModelInterface.GetCommercialContractDetail(CSItem.ContractCode,CSItem.CommContractsVersionID);

                            foreach (RM.CommercialContractServiceDetail service in contractDetail.Services)
                            {
                                /*  calcolare il totale */
                                monthBilling += service.PriceMonthly.GetValueOrDefault(0);
                                /* impostare la testata */
                                List<RM.CommercialContractServiceItemDetail> serviceItems = new List<RM.CommercialContractServiceItemDetail>(service.ServiceItems);

                                foreach (RM.CommercialContractServiceItemDetail serviceItem in serviceItems)
                                {   /* i need to get the total of discount items*/
                                    if (serviceItem.IsDiscountArticle)
                                    {
                                       monthDiscount += serviceItem.PriceMonthly.GetValueOrDefault(0);
                                    }
                                }
                            }

                            CSItem.MonthBillingNoVat = decimal.Round((monthBilling - monthDiscount), 2);
                            listContractSummary.Add(CSItem);
                        } //if (!notificationJustSent)
                    }//if (canSendMail)
                    listContractProcessed.Add(CSItem);
                } //foreach
                
                /* se ci sono contratti per cui inviare il riepilogo*/
                if (listContractSummary.Count > 0)
                {
                    /** Set All Parameters **/
                    ntfParameters.Add(
                    new NTF.Parameter("CONTRACTSUMMARY", listContractSummary.Select(x => new
                    {
                        CONTRACTCODE = x.ContractCode,
                        CONTRACTSALESOPERATOR = x.ContractSalesOperator,
                        EXPIRATIONDATE = x.ExpirationDate.ToString("dd/MM/yyyy"),
                        LOGIN = x.CustomerLogin,
                        MONTHBILLINGNOVAT = x.MonthBillingNoVat,
                        PARTITAIVA = x.CustomerPIVA,
                        RAGIONESOCIALE = x.CustomerName
                    }).ToList()));
                    ntfParameters.Add(new NTF.Parameter("EXPIRYDATEFROM", dateLowerLimit.ToString("dd/MM/yyyy")));
                    ntfParameters.Add(new NTF.Parameter("EXPIRYDATETO", dateUpperLimit.ToString("dd/MM/yyyy")));

                    /*** End Set Parameters*/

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
                    /* save commcontractscommunications for each Contract in listContractSummary  list */
                    foreach (ContractSummary cSum in listContractSummary)
                    {
                        /*****************/
                        communication.CommContractsId = cSum.CommContractsId;
                        communication.CustomerId = cSum.CustomerId;
                        communication.LoginId = cSum.CustomerLoginId;
                        communication.LanguageISOCode = languageIsoCode;
                        communication.ServiceTypeCode = serviceType.ToString();
                        communication.NotificationTypeCode = notificationType.ToString();
                        communication.CommunicationDataOnUtc = dataSendUtc;
                        communication.UniqueContextCode = cSum.UniqueContextCode;
                        communication.CommContractsVersionID = cSum.CommContractsVersionID;
                        communication.MultiOrdersID = cSum.MultiOrdersID.Trim();
                        /*****************/
                        /* save commcontractscommunications for each email in email list */
                        foreach (CommunicationRecipient communicationRecipient in communicationRecipients)
                        {
                            communication.Recipient = communicationRecipient.Email;
                            communication.RecipientType = communicationRecipient.RecipientType;
                            int communicationId = technorailModelInterface.InsertCommContractsCommunications(communication.CommContractsId, communication.CustomerId, communication.LoginId, communication.LanguageISOCode, communication.ServiceTypeCode, communication.NotificationTypeCode, communication.Recipient, communication.Subject, communication.Content, communication.CommunicationDataOnUtc, communication.UniqueContextCode, communication.CommContractsVersionID, communication.MultiOrdersID, communication.RecipientType);
                        }
                        
                        Result.ContractsProcessed.Add(new RM.WFExpiringContractsAlertSummary_Response_ContractProcessed()
                        {
                            ContractCode = cSum.ContractCode,
                            IsAutoRenew = isAutoRenew,
                            ExpiringDate = cSum.ExpirationDate,
                            SentMail = true,
                            NotificationJustSent = false,
                            Error = ""
                        });
                    }

                }  //  if (listContractSummary.Count > 0)
                else // (listContractSummary.Count <= 0)
                {
                    if (listContractProcessed.Count > 0)
                    {
                        foreach (ContractSummary cProc in listContractProcessed)
                        {
                            Result.ContractsProcessed.Add(new RM.WFExpiringContractsAlertSummary_Response_ContractProcessed()
                            {
                                ContractCode =cProc.ContractCode,
                                IsAutoRenew = isAutoRenew,
                                ExpiringDate = cProc.ExpirationDate,
                                SentMail = (cProc.CanSendMail && !cProc.NotificationJustSent),
                                NotificationJustSent = cProc.NotificationJustSent,
                                Error = ""
                            });
                        }
                    }
                    else
                    {
                        Result.ContractsProcessed.Add(new RM.WFExpiringContractsAlertSummary_Response_ContractProcessed()
                        {
                            ContractCode = notificationTypeName,
                            IsAutoRenew = isAutoRenew,
                            ExpiringDate = dateUpperLimit,
                            SentMail = false,
                            NotificationJustSent = true,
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
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_EXPIRINGCONTRACTSALERT_FAILED, e))
                {                    
                    SystemException = e
                };
            }
        }

        private List<string> GetSalesOperatorAddress(int OperatorId,List<internalRecipientAddressData>listAddressData)
        {
            List<string> retList = new List<string>();
            if (OperatorId > 0)
            {
                var listEmails = (listAddressData.Where(s => s.AddressId == OperatorId).Select(s => s.Email).SingleOrDefault());
                if (listEmails != null)
                {
                    retList = listEmails.Split(';').ToList();
                }
            }
            return retList;
        }

        private bool isNotificationJustSent(int commContractsID, string serviceTypeCode, string notificationTypeCode, List<CommunicationRecipient> listRecipients, string uniqueContextCode, int commContractsVersionID, string multiOrdersID)
        {    //Check if a notification email for this contract were already sent,
             //(so check if exists a saved notification on CommContractsCommunications one row whith the same Key:
             // commContractsID, serviceTypeCode, notificationTypeCode, uniqueContextCode, commContractsVersionID, multiOrdersID
             //If a notif email for contract is just sent I've at least one row:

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

        private NTF.NotificationTypes getNotificationTypes(string typeName, bool isAutoRenew)
        {
            NTF.NotificationTypes notificationTypes = null;


            switch (typeName)
            {
                case "ExpIntAuto": // Auto Renew Contract Summary to DefaultEmail
                    notificationTypes = NTF.NotificationTypes.CommercialContractsAutoRenewExpirationSummary;
                    break;
                default:
                    notificationTypes = NTF.NotificationTypes.CommercialContractsAutoRenewExpirationSummary;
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
