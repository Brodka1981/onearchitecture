using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Data;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Aruba.Interfaces.ReadModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO;
using Aruba.Workflow.Operator.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class OPSendMailForCommercialContractsOrders : OperationBase<DTO.SendMailForCommercialContractsOrdersInfo, DTO.PostNotificationEvent, NullWorkflowOperationValidator<DTO.SendMailForCommercialContractsOrdersInfo>>
    {
        CommercialContractHelpers helper = new CommercialContractHelpers();

        private string FormatPrice(decimal price)
        {
            return price.ToString("F2");
        }

        private CustomerInfoContactData GetAnagraficaDetails(int customerId, string contractCode)
        {
            var customerData = new CustomerInfoContactData();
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

            TECHNO_COMM_ReadModelInterface readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            ReadModel.CommercialContractDetail commercialContractDetail = readModelInterface.GetCommercialContractDetail(contractCode, null);
            customerData.Login = commercialContractDetail.Login;

            return customerData;
        }


        private string GetStringOrderDetails(List<CommercialContractServiceOrder> listOfOrders)
        {
            decimal totServicesPrice = 0;
            decimal totServicesOneTime = 0;
            decimal totServicesDiscount = 0;
            decimal totPriceWithoutVat = 0;
            decimal totPriceWithVat = 0;
            decimal totPriceVat = 0;

            var sb = new StringBuilder();

            sb.AppendLine("<table class='cGrid'>");
            sb.AppendLine(string.Format("<caption> Multiordine: {0} </caption>", Parameter.IDMultiOrder));

            sb.AppendLine("<thead><tr><th>Ordine</th><th>Descrizione</th><th>Quantità</th><th>Prezzo</th></tr></thead>");

            sb.AppendLine("<tbody>");
            foreach (var order in listOfOrders.Where(o=>o.OrderInserted>0).OrderBy(o=>o.OrderInserted))
            {

                if (order.ServiceType == DTO.Enums.CommContractsServiceType.Discount)
                {
                    var servicePrice = order.Articles.Sum(a => a.Price);

                    totServicesDiscount += order.Articles.Where(x => x.IsDiscount).Sum(a => a.Price);

                    sb.AppendLine("<tr>");
                    sb.AppendLine(string.Format("<td>{0}</td>", order.OrderInserted));
                    sb.AppendLine(string.Format("<td>{0}</td>", order.ServiceName));
                    sb.AppendLine("<td class='cGridTdNum'></td>");
                    sb.AppendLine(string.Format("<td class='cGridTdNum'>{0}</td>", FormatPrice(servicePrice)));
                    sb.AppendLine("</tr>");
                }
                else
                {
                    var servicePrice = order.Articles.Where(a => !a.IsUnaTantum && a.Price > 0).Sum(a => a.Price);
                    totServicesPrice += servicePrice;

                    sb.AppendLine("<tr>");
                    sb.AppendLine(string.Format("<td>{0}</td>", order.OrderInserted));
                    sb.AppendLine(string.Format("<td>{0}</td>", order.ServiceName));
                    sb.AppendLine("<td class='cGridTdNum'></td>");
                    sb.AppendLine(string.Format("<td class='cGridTdNum'>{0}</td>", FormatPrice(servicePrice)));
                    sb.AppendLine("</tr>");

                    foreach (var article in order.Articles
                        .OrderBy(o => o.IsUnaTantum)
                        .ThenBy(o => o.IsDiscount)
                        .ThenByDescending(o => o.IsMasterServiceArticle))
                    {
                        if (article.IsDiscount && article.Price == 0)
                        {
                            continue;
                        }

                        if (article.Quantity > 0)
                        {
                            sb.AppendLine("<tr>");
                            sb.AppendLine("<td></td>");
                            sb.AppendLine(string.Format("<td>{0}</td>", article.Description));
                            sb.AppendLine(string.Format("<td class='cGridTdNum'>{0}</td>", article.Quantity));
                            sb.AppendLine(string.Format("<td class='cGridTdNum'>{0}</td>", (article.IsDiscount || article.IsUnaTantum) ? FormatPrice(article.Price) : ""));
                            sb.AppendLine("</tr>");
                        }

                        //set total
                        if (article.IsUnaTantum && !article.IsDiscount)
                        {
                            totServicesOneTime += article.Price;
                        }

                        if (article.IsDiscount)
                        {
                            totServicesDiscount += article.Price;
                        }
                    }
                }

                //Separator
                sb.AppendLine("<tr><td>&nbsp;</td><td>&nbsp;</td><td>&nbsp;</td><td>&nbsp;</td></tr>");
            }

            totPriceWithoutVat = totServicesPrice + totServicesOneTime + totServicesDiscount;

            totPriceWithVat = helper.VatValuePrice(totPriceWithoutVat, Parameter.VatRate);
            totPriceVat = totPriceWithVat - totPriceWithoutVat;

            sb.AppendLine("<tfoot>");
            sb.AppendLine(string.Format("<tr><th colspan = '3'>Totale componenti</th><th>{0}</th></tr>", FormatPrice(totServicesPrice)));
            sb.AppendLine(string.Format("<tr><th colspan = '3'>Costi una tantum</th><th>{0}</th></tr>", FormatPrice(totServicesOneTime)));
            if (totServicesDiscount != 0)
            {
                sb.AppendLine(string.Format("<tr><th colspan = '3'>Sconti</th><th>{0}</th></tr>", FormatPrice(totServicesDiscount)));
            }
            sb.AppendLine(string.Format("<tr><th colspan = '3'>Totale senza IVA</th><th>{0}</th></tr>", FormatPrice(totPriceWithoutVat)));
            sb.AppendLine(string.Format("<tr><th colspan = '3'>IVA {1}%</th><th>{0}</th></tr>", FormatPrice(totPriceVat), Parameter.VatRate.ToString("F0")));
            sb.AppendLine(string.Format("<tr><th colspan = '3'>Totale con IVA</th><th>{0}</th></tr>", FormatPrice(totPriceWithVat)));
            sb.AppendLine("</tfoot>");

            sb.AppendLine("</tbody>");
            sb.AppendLine("</table>");

            return sb.ToString();
        }

        private int GetMailTemplateId(DTO.Enums.CommContractsRequestSavingType savingType)
		{
            //get template to use
            if (Parameter.SavingType == DTO.Enums.CommContractsRequestSavingType.FirstOrder)
            {
                return ConfigurationManager.AppSettings.Get("mail.template.firstPurchase").ToInt(0);

            }else if (Parameter.SavingType == DTO.Enums.CommContractsRequestSavingType.Upgrade)
            {
                return ConfigurationManager.AppSettings.Get("mail.template.upgrade").ToInt(0);

            }
            else if (Parameter.SavingType == DTO.Enums.CommContractsRequestSavingType.Renew || Parameter.SavingType == DTO.Enums.CommContractsRequestSavingType.ForcedRenew)
            {
                return ConfigurationManager.AppSettings.Get("mail.template.renew").ToInt(0);

            }
            else
            {
                return 0;
            }
        }

        private bool GenarateMail( )
        {

                //Get Customer Data
                var customerData = GetAnagraficaDetails(Parameter.CustomerID, Parameter.ContractCode);
                int duration = Parameter.Duration;
                decimal total = 0;

                //Get total price
                foreach (var order in Parameter.Orders)
                {
                    foreach (var article in order.Articles)
	                {
                        total += article.Price;
	                }
                }

                decimal totalWithVat = helper.VatValuePrice(total, Parameter.VatRate);

                //Built deliveryData
                var deliveryData = new List<DTO.PostDeliveryData>();
                deliveryData.Add(new DTO.PostDeliveryData
                    {
                        ChannelID = 1,
                        Recipient = customerData.Email,
                        ID = Guid.NewGuid()
                    });

                //Add copy address if exists
                string mailCopyAddress = ConfigurationManager.AppSettings["copy.mail.address.from"];
                if (!string.IsNullOrEmpty(mailCopyAddress))
                {
                    deliveryData.Add(new DTO.PostDeliveryData
                    {
                        ChannelID = 1,
                        Recipient = mailCopyAddress,
                        ID = Guid.NewGuid(),
                        IsCopy = true,
                        SubjectCopyPrefix = "(copia) "
                    });
                }

                //Built Notification DTO
                var notificationEvent = new DTO.PostNotificationEvent();
                notificationEvent.DeliveryData = deliveryData;
                notificationEvent.CompanyCode = "ARUBA";
                notificationEvent.BrandCode = "Aruba";

                //Set template to use
                notificationEvent.NotificationTypeID = GetMailTemplateId(Parameter.SavingType);

                //Built the order details string
                string strOrderRows = GetStringOrderDetails(Parameter.Orders);

                //Built Notification DTO
                notificationEvent.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
                    {

                        new DTO.PostNotificationEventParameter() {Name = "FIRSTNAME", Value = customerData.FirstName },
                        new DTO.PostNotificationEventParameter() {Name = "LASTNAME", Value = customerData.LastName},
                        new DTO.PostNotificationEventParameter() {Name = "FISCALCODE", Value =  customerData.FiscalCode},
                        new DTO.PostNotificationEventParameter() {Name = "VATNUMBER", Value =  customerData.VatNumber1},
                        new DTO.PostNotificationEventParameter() {Name = "ADDRESS", Value =  customerData.StreetAddress},
                        new DTO.PostNotificationEventParameter() {Name = "CITY", Value =  customerData.City},
                        new DTO.PostNotificationEventParameter() {Name = "PROVINCE", Value =  customerData.Province},
                        new DTO.PostNotificationEventParameter() {Name = "ZIPCODE", Value =  customerData.ZipCode},
                        new DTO.PostNotificationEventParameter() {Name = "PHONE", Value =  customerData.PhoneNumber.Number},
                        new DTO.PostNotificationEventParameter() {Name = "FAX", Value =  customerData.FaxNumber.Number},
                        new DTO.PostNotificationEventParameter() {Name = "EMAIL", Value =  customerData.Email},
                        new DTO.PostNotificationEventParameter() {Name = "LOGIN", Value = customerData.Login},
                        new DTO.PostNotificationEventParameter() {Name = "ORDERDETAILS", Value = strOrderRows},
                        new DTO.PostNotificationEventParameter() {Name = "MONTHS", Value = duration.ToString()},
                        new DTO.PostNotificationEventParameter() {Name = "MULTIORDERID", Value = Parameter.IDMultiOrder},
                        new DTO.PostNotificationEventParameter() {Name = "DATE", Value = DateTime.Now.ToString("dd/MM/yyyy")},
                        new DTO.PostNotificationEventParameter() {Name = "TOTAL", Value = FormatPrice(total)},
                        new DTO.PostNotificationEventParameter() {Name = "TOTALWITHVAT", Value = FormatPrice(totalWithVat)},
                        new DTO.PostNotificationEventParameter() {Name = "CONTRACTCODE", Value = Parameter.ContractCode}
                    };

                notificationEvent.Username = UserContext.UserName;
                notificationEvent.LanguageID = 1;
                notificationEvent.OrderID = null;
                notificationEvent.UserID = Parameter.CustomerID;

                Result = notificationEvent;

            return true;
        }


        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailForCommercialContractsOrders(DTO.SendMailForCommercialContractsOrdersInfo parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                GenarateMail();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesDcsOrder.ERR_DCSORDER_SEND_MAIL_FAILED, e))
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {

        }
    }

    class CustomerInfoContactData : ReadModel.CustomerInfoContactData
    {
        public string Login { get; set; }
    }
}
