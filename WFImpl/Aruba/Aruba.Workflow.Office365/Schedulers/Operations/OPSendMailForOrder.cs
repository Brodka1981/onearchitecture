using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Aruba.Workflow.Office365.Order;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class OPSendMailForOrder : OperationBase<DTO.SendMailForOrderInfo, ReadModel.PostNotificationEventResult, NullWorkflowOperationValidator<DTO.SendMailForOrderInfo>>
    {
        private decimal VatValuePrice(decimal price)
        {
            decimal vatValue = Parameter.OrderVatValue;

            decimal vatValuePrice = price * (1 + (vatValue) / 100);

            return Math.Round(vatValuePrice,2);
        }

        private ReadModel.CustomerInfoContactData GetAnagraficaDetails(int customerId)
        {
            var customerData = new ReadModel.CustomerInfoContactData();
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

        private string GetStringOrderDetails(List<DTO.ProductInfo> listOfProducts, DTO.VoucherUsedDetails voucherDetails)
        {
            var whitespace = " ";
            var sb = new StringBuilder();
            foreach (var product in Parameter.ListOfProducts)
            {
                foreach (var article in product.Articles.ListOfArticles)
                {
                    string purchaseDetail = Parameter.IsRenewal ? article.IsRenew ? whitespace + "rinnovo" + whitespace : whitespace + "upgrade" + whitespace : whitespace;

                    if(article.Quantity == 1)
                        sb.AppendLine(string.Format("- {0}{1}{2} licenza per", article.Description, purchaseDetail, article.Quantity));
                    else
                        sb.AppendLine(string.Format("- {0}{1}{2} licenze per", article.Description, purchaseDetail, article.Quantity));

                    if(article.Duration == 1)
                        sb.AppendLine(string.Format("{0} mese", article.Duration));
                    else
                        sb.AppendLine(string.Format("{0} mesi", article.Duration));
                    sb.AppendLine("<BR>");
                }
            }

            if(voucherDetails != null)
            {
                sb.AppendLine(string.Format("- Buono sconto {0} ", voucherDetails.VoucherCode));
            }

            return sb.ToString();
        }

        private DTO.PostNotificationEvent GenerateMail(DTO.SendMailForOrderInfo orderInfo)
        {
            var orderId = orderInfo.IDOrder;
            var customerId = orderInfo.CustomerID;
            var listOfArticle = orderInfo.ListOfProducts[0].Articles.ListOfArticles;
            var voucherDetails = orderInfo.VoucherDetails;

            //Built Notification DTO
            var notificationEvent = new DTO.PostNotificationEvent();

            try
            {
                //Get Customer Data
                var customerData = GetAnagraficaDetails(customerId);
                int duration = listOfArticle.Min(a => a.Duration);
                decimal total = 0;

                //Get total price
                foreach (var article in listOfArticle)
                {
                    total += OrderHelpers.GetItemPrice(article);
                }

                if(voucherDetails != null)
                {
                    total += voucherDetails.TotalDiscountAmount;
                }

                decimal totalWithVat = VatValuePrice(total);
                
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
                
                //Set template to use
                if (!Parameter.IsRenewal)   //First purchase
                {                    
                    notificationEvent.NotificationTypeID = (int)NotificationType.Office365_FirstPurchaseOrder;
                }
                else
                {
                    if (listOfArticle.Any(a => !a.IsRenew))   //Upgrade
                    {
                        notificationEvent.NotificationTypeID = (int)NotificationType.Office365_UpgradeOrder;
                    }
                    else   //Renew
                    {
                        notificationEvent.NotificationTypeID = (int)NotificationType.Office365_RenewOrder;
                    }
                }                
                
                //Built the order details string
                string strOrderRows = GetStringOrderDetails(Parameter.ListOfProducts, Parameter.VoucherDetails);

                //Built Notification DTO
                notificationEvent.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
                {
                    new DTO.PostNotificationEventParameter() {Name = "ORDERDETAILS", Value = strOrderRows},
                    new DTO.PostNotificationEventParameter() {Name = "SERVICENAME", Value = listOfArticle.First().Description},                    
                    new DTO.PostNotificationEventParameter() {Name = "ORDERID", Value = orderId.ToString()},
                    new DTO.PostNotificationEventParameter() {Name = "ORDERDATE", Value = DateTime.Now.ToString("dd/MM/yyyy")},
                    new DTO.PostNotificationEventParameter() {Name = "TOTALWITHVAT", Value = totalWithVat.ToString("F2")},
                };

                notificationEvent.DeliveryData = deliveryData;
                notificationEvent.CompanyCode = UserContext.CompanyCode;
                notificationEvent.BrandCode = UserContext.CompanyCode;
                notificationEvent.ServiceID = orderInfo.ServiceID;
                notificationEvent.Username = UserContext.UserName;
                notificationEvent.LanguageID = 1;
                notificationEvent.OrderID = orderId;
                notificationEvent.UserID = customerId;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365ORDER_SEND_MAIL, e);
            }

            return notificationEvent;
        }        

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailForOrder(DTO.SendMailForOrderInfo parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {                
                var notificationEvent = GenerateMail(Parameter);
                var wf = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", notificationEvent);
                if (wf != null)
                    Result = wf.GetResultValue<ReadModel.PostNotificationEventResult>();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SEND_MAIL_FAILED,e);
            }
        }

        public override void Reverse()
        {
        }
    }
}
