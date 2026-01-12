using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;
using System.Text;


namespace Aruba.Workflow.Operator
{
    public class OPSendEmailContractCommunication : OperationBase<DTO.CommercialContractCommunicationSendEmailRequest, ReadModel.CommercialContractNullWorkflowResult, SendEmailContractCommunicationValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSendEmailContractCommunication(DTO.CommercialContractCommunicationSendEmailRequest parameter) : base(parameter) { }

 
        public override void Run()
        {
            Result = new ReadModel.CommercialContractNullWorkflowResult();

            DTO.CommercialContractCommunicationSendEmailRequest sendEmailData = Parameter;
            DTO.CommercialContractCommunication communication = new DTO.CommercialContractCommunication();

            var modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var tecno_CUST_ReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            NTF.ServiceTypes serviceType = NTF.ServiceTypes.CommercialContract;
            NTF.NotificationTypes notificationType = NTF.NotificationTypes.ConfPrimoOrdine;
            List<NTF.Parameter> ntfParameters = new List<NTF.Parameter>();   /* Parametri della notifica */
            NTF.AdditionalInfo additionalInfo = new NTF.AdditionalInfo();  /* informazioni aggiuntive a fini di ricerca (opzionali) */
            List<NTF.Recipient> recipients = new List<NTF.Recipient>(); /* indirizzo email, numero di telefono o utente notifica push */

            String uniqueContextCode = Guid.NewGuid().ToString();
            DateTime dataSendUtc = DateTime.UtcNow;
            String languageIsoCode = "it";
            String contractCode = "";
            int companyId = 1;
            bool isBillingBody = false;
            decimal totalWithVat = 0;
            decimal totalWithoutVat = 0;
            decimal vatRate = 0;

            try
            {
                switch (Regex.Replace(sendEmailData.OperationType, @"\s", "").ToLower())
                {
                    case "primoacquisto":
                        notificationType = NTF.NotificationTypes.ConfPrimoOrdine;
                        break;
                    case "upgrade":
                        notificationType = NTF.NotificationTypes.ConfUpgradeOrdine;
                        break;
                    case "rinnovo":
                    case "rinnovoforzato":
                        notificationType = NTF.NotificationTypes.ConfOrdineRinnovo;
                        break;
                    default:
                        // error
                        //throw new WorkflowOperationException("NOTIFICATIONTYPES DOES NOT EXIST");
                        break;
                }

                /* cerco i dato del contratto */
                ReadModel.CommercialContract contract = technoCommReadModelInterface.GetCommercialContract(sendEmailData.ContractId);
                if (contract != null)
                {
                    if (!contract.IsFlexible) /*SWOCF21-161*/
                    { 
                        var modelAnagrafica = tecno_CUST_ReadModelInterface.GetAnagraficaByLoginId(contract.LoginId);
                        var customerId = modelAnagrafica.IDAnagrafica;

                        communication.CommContractsId = contract.ContractId;
                        communication.CustomerId = customerId;
                        communication.LoginId = contract.LoginId;
                        communication.LanguageISOCode = languageIsoCode;
                        communication.ServiceTypeCode = serviceType.ToString();
                        communication.NotificationTypeCode = notificationType.ToString();
                        communication.Recipient = String.IsNullOrWhiteSpace(contract.ContractEmail) ? contract.Customer.Email : contract.ContractEmail;
                        communication.CommunicationDataOnUtc = dataSendUtc;
                        communication.UniqueContextCode = uniqueContextCode;
                        communication.CommContractsVersionID = sendEmailData.ContractVersionId;
                        communication.MultiOrdersID = sendEmailData.MultiOrderID.Trim();
                        communication.RecipientType = 0;

                        companyId = contract.CompanyId;
                        contractCode = contract.ContractCode;
                        isBillingBody = contract.IsBillingBody;

                        /* cerco i dati del multiordine */

                        var dateNextRenewServiceDate = contract.NextRenewServiceDate;

                        var months = 0;

                        ReadModel.CommercialContractMultiOrderInfoResult multiOrders = technoCommReadModelInterface.GetCommercialContractMultiOrder(sendEmailData.ContractId, sendEmailData.ContractVersionId, sendEmailData.MultiOrderID.Trim());

                        /* se IsBillingBody 1 prezzo item non visibile, il prezzo servizio non è mai visbile */
                        var sb = new StringBuilder();

                        sb.Append("<table style=\"width:100%;\">");

                        /* cerco i dettagli del multiordine */
                        if (multiOrders != null)
                        {

                            foreach (ReadModel.CommercialContractMultiOrderInfo multiOrder in multiOrders.MultiOrders)
                            {
                                ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(multiOrder.MultiOrderID);
                                if (orderTotal != null)
                                {
                                    totalWithVat += orderTotal.TotalWithVat;
                                    totalWithoutVat += orderTotal.TotalWithoutVat;
                                    vatRate = orderTotal.VatRate;
                                }
                                foreach (ReadModel.CommercialContractOrderInfo order in multiOrder.Orders)
                                {

                                    if (months == 0)
                                    {
                                        int orderID = !order.OrderID.HasValue ? 0 : order.OrderID.Value;

                                        ReadModel.OrderDetails ordine = technoCommReadModelInterface.GetOrderDetail(orderID);
                                        var orderDate = ordine.DataOrdine;

                                        months = 12 * (dateNextRenewServiceDate.Value.Year - orderDate.Value.Year) + dateNextRenewServiceDate.Value.Month - orderDate.Value.Month;

                                        if (months == 0) months += 1;
                                    }

                                    sb.Append("<tr>");
                                    sb.Append("<th style =\"text-align:left;white-space: nowrap;\">Ordine</th>");
                                    sb.Append("<th colspan =\"2\" style=\"text-align:left\">Descrizione</th>");
                                    sb.Append("<th style=\"text-align:left\"></th>");
                                    sb.Append("</tr><tr>");
                                    sb.AppendFormat("<td style=\"white-space: nowrap;\">{0}</td>", order.OrderID);
                                    sb.AppendFormat("<td colspan =\"2\">{0}</td>", order.Description);
                                    sb.Append("<td style=\"text-align:right\"></td>");
                                    sb.Append("</tr>");
                                    sb.Append("<tr>");
                                    sb.Append("<th></th>");
                                    sb.Append("<th style =\"text-align:left\">Articolo</th>");
                                    sb.Append("<th style =\"text-align:right;white-space: nowrap;\">Qta</th>");

                                    if (contract.IsBillingBody)
                                    {
                                        sb.Append("<th style =\"text-align:right\"></th>");
                                    }
                                    else
                                    {
                                        sb.Append("<th style =\"text-align:right;white-space: nowrap;\">Prezzo</th>");
                                    }

                                    sb.Append("</tr>");

                                    int orderId = order.OrderID.Value;
                                    ReadModel.CommercialContractOrderDetail orderDetails = technoCommReadModelInterface.GetCommercialContractOrderDetail(orderId);
                                    if (orderDetails != null)
                                    {
                                        foreach (ReadModel.CommercialContractItem orderItem in orderDetails.Items)
                                        {
                                            sb.Append("<tr>");
                                            sb.Append("<td></td>");
                                            sb.AppendFormat("<td>{0}</td>", orderItem.ArticleDescription);
                                            sb.AppendFormat("<td style=\"text-align:right;white-space: nowrap;\">{0}</td>", orderItem.Quantity);

                                            if (contract.IsBillingBody)
                                            {
                                                sb.Append("<td style =\"text-align:right\"></td>");
                                            }
                                            else
                                            {
                                                decimal itemPrice = decimal.Round(orderItem.Price.Value, 2);
                                                string strItemPrice = String.Format("{0:N2}", itemPrice);
                                                sb.AppendFormat("<td style =\"text-align:right;white-space: nowrap;\">{0}€ </td>", strItemPrice);
                                            }
                                            sb.Append("</tr>");
                                        }
                                    }
                                }
                            }
                        }

                        sb.Append("</table>");
                        string strTotalWithVat = String.Format("{0:N2}", totalWithVat);
                        recipients.Add(new NTF.Recipient(communication.Recipient.Trim(), NTF.AddressTypes.Mail));

                        additionalInfo.CustomerID = communication.CustomerId;
                        additionalInfo.CompanyID = companyId;
                        additionalInfo.OrderID = 0.ToString();
                        additionalInfo.ServiceID = 0;
                        additionalInfo.ContractCode = contractCode;
                        additionalInfo.UniqueContextCode = uniqueContextCode;

                        ntfParameters.Add(new NTF.Parameter("CONTRACTCODE", contractCode));
                        ntfParameters.Add(new NTF.Parameter("MONTHS", months));
                        ntfParameters.Add(new NTF.Parameter("MULTIORDERID", sendEmailData.MultiOrderID.Trim()));
                        ntfParameters.Add(new NTF.Parameter("ORDERDETAILS", sb.ToString()));
                        ntfParameters.Add(new NTF.Parameter("TOTALWITHVAT", strTotalWithVat));


                        NTF.NotificationsCaller.SendNotification(
                            serviceType,
                            notificationType,
                            recipients: recipients,
                            parameters: ntfParameters,  /* Parametri della notifica */
                            languageIsoCode: languageIsoCode,  /* lingua del template */
                            additionalInfo: additionalInfo,  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                            customInfo: null    /* oggetto generico con info non previste negli AdditionalInfo (opzionale) */
                            );

                        int communicationId = modelInterface.InsertCommContractsCommunications(communication.CommContractsId, communication.CustomerId, communication.LoginId, communication.LanguageISOCode, communication.ServiceTypeCode, communication.NotificationTypeCode, communication.Recipient, communication.Subject, communication.Content, communication.CommunicationDataOnUtc, communication.UniqueContextCode, communication.CommContractsVersionID, communication.MultiOrdersID, communication.RecipientType);
                    }
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACT_DOES_NOT_EXIST);

                }


            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_SENDEMAIL_EXCEPTION, e))
                {
                    SystemException = e
                };
            }
        }
       public override void Reverse()
        {
        }
     }
}