using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
//using System.Web.Mail;
using System.Net.Mail;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Aruba.ServiceReferences;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.ArubaWF.DcServices.WFOrder
{
    public class OPSendMailForOrder : OperationBase<DTO.SendMailForOrderInfo, DTO.PostNotificationEvent, SendMailForOrderValidator>
    {
        #region Utility

        private readonly int[] NonSplitedArticleIds = { 2351, 2106, 899 };

        private int GetTotalArticleQuantity(Aruba.Business.DTO.ArticleInfo article)
        {
            if (NonSplitedArticleIds.All(x => x != article.ProductID))
            {
                return article.Quantity;
            }
            else
            {
                return article.TotalQuantity == 0
                    ? article.Quantity
                    : article.TotalQuantity;
            }
        }

        private int GetActivationPriceArticle()
        {
            return Convert.ToInt32(ConfigurationManager.AppSettings["activation.price.article"]);
        }

        private string FormatPrice(decimal price)
        {
            return Math.Round(price, 2, MidpointRounding.AwayFromZero).ToString("F2");
        }

        private bool IsDrawnup(int paymentId)
        {
            bool isDrawnup = false;
            if (paymentId == 100)
                isDrawnup = true;
            return isDrawnup;
        }

        private decimal VatValuePrice(decimal price)
        {
            decimal vatValue = Parameter.OrderVatValue;

            decimal vatValuePrice = price * (1 + (vatValue) / 100);

            return Math.Round(vatValuePrice,2);
        }

        private bool CreateFolder(string path)
        {
            try
            {
                if (System.IO.Directory.Exists(path))
                {
                    return false;
                }
                System.IO.DirectoryInfo di = System.IO.Directory.CreateDirectory(path);
                return true;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_MAIL_CREATE_FOLDER)
                {
                    SystemException = e
                };
            }
        }

        private bool IsAccounting(string login, ArubaTechnorailDAL dal)
        {
            var isAccounting = dal.ArubaTechnorailContext.USP_GetIDRivenditore(login).FirstOrDefault().HasValue;
            return isAccounting;
        }

        private void Send_Email(string subject, string body, string attach, string addressee, string sender)
        {
            MailMessage message = new MailMessage();
            message.IsBodyHtml = false;


            if (Convert.ToBoolean(ConfigurationManager.AppSettings["sendMailToClient"]))
            {
                message.To.Add(addressee);
                //message.To = addressee;
                message.From = new MailAddress(sender);
                message.Subject = subject;
            }
            else
            {
                message.To.Add(ConfigurationManager.AppSettings["custom.mail.address.to"]);
                message.From = new MailAddress(sender);
                message.Subject = "COPY_NOT_FUNC_" + subject;
            }

            message.BodyEncoding = System.Text.Encoding.UTF8;

            if (attach != null && !attach.Equals(""))
                if (attach.IndexOf("§") > 0)
                {
                    var splitAttach = attach.Split('§');
                    for (int i = 0; i < splitAttach.Count(); i++)
                    {
                        Attachment afile = new Attachment(splitAttach[i]);
                        message.Attachments.Insert(i, afile);
                    }
                }
                else
                {
                    Attachment afile = new Attachment(attach);
                    message.Attachments.Add(afile);
                }

            message.Body = body;
            SmtpClient smptClient = new SmtpClient(ConfigurationManager.AppSettings["postauscita"]);

            try
            {
                smptClient.Send(message);
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SEND_MAIL_FAILED,e) ;
            }
        }

        #endregion

        #region EMail method
        private string GeneratePostalPaymentForm(int orderId, int customerId)
        {
            string pathPostalPayementForm_PDF = "";

            //TODO: Gestione codice accessorio per Bundle BASIC
            string nomeFileBolletino = orderId + "_" + DateTime.Now.ToString("yyMMddhhmm") + ".pdf";

            //Determino i dati anagrafici del Customer
            ArubaTechnorailDAL techdal = new ArubaTechnorailDAL();

            try
            {
                using (var context = techdal.ArubaTechnorailContext)
                {
                    //Recupero dati anagrafici
                    var customerData = new ReadModel.CustomerInfoContactData();
                    var usp_GetAnagraficaDetails = context.USP_GetAnagraficaDetails(customerId).ToList();

                    if (usp_GetAnagraficaDetails.Count() > 0)
                    { 
                            customerData.FirstName = usp_GetAnagraficaDetails.Select(x => x.Nome).FirstOrDefault();
                            customerData.LastName = usp_GetAnagraficaDetails.Select(x => x.CognomeRs).FirstOrDefault();
                            customerData.StreetAddress = usp_GetAnagraficaDetails.Select(x => x.Indirizzo).FirstOrDefault();
                            customerData.City = usp_GetAnagraficaDetails.Select(x => x.Comune).FirstOrDefault();
                            customerData.Province = usp_GetAnagraficaDetails.Select(x => x.Pr).FirstOrDefault();
                    }
                    else
                        throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_GET_CST_DATA);

                    string firstNameLastName = customerData.FirstName + " " + customerData.LastName;
                    string address = customerData.StreetAddress;
                    string city = customerData.City + " - " + customerData.Province;

                    //Determino i costi degli articoli, il Costo Totale Mensile, il costo Totale Attivazione
                    decimal totalMonthlyPrice = 0;
                    decimal totalOneTimePrice = 0;
                    
                    var usp_GetItemDetails = context.USP_GetItemDetails(orderId).ToList();

                    if (usp_GetItemDetails.Count() > 0)
                    {
                        totalMonthlyPrice = usp_GetItemDetails.Where(c => c.IDArticolo != GetActivationPriceArticle()).Sum(c => c.Costo).GetValueOrDefault();
                        totalOneTimePrice = usp_GetItemDetails.Where(c => c.IDArticolo == GetActivationPriceArticle()).Sum(c => c.Costo).GetValueOrDefault();
                    }
                    else
                        throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_GET_ITEMS_DATA);

                    decimal totalMonthlyVatPrice = VatValuePrice(totalMonthlyPrice);
                    decimal totalOneTimeVatPrice = VatValuePrice(totalOneTimePrice);

                    string localPathDocService = ConfigurationManager.AppSettings["PathDocService"];
                    string publicPath = ConfigurationManager.AppSettings["public.path"];

                    //Chiamata DocGenerator.creaBollettinoPremarcatoPdf
                    var wsDocGenClient = new ServiceManager().GetGeneraDocumentoService();
                    nomeFileBolletino = System.IO.Path.Combine(localPathDocService, nomeFileBolletino);
                    string pathFilePDF = wsDocGenClient.creaBollettinoPremarcatoPdf(firstNameLastName, address, city, FormatPrice(totalMonthlyVatPrice + totalOneTimeVatPrice), orderId.ToString(), nomeFileBolletino);

                    if (System.IO.Path.GetFileName(pathFilePDF).Equals(System.IO.Path.GetFileName(nomeFileBolletino)))
                    {
                        string oldFileName = System.IO.Path.GetFileName(pathFilePDF);
                        string remotePath = ConfigurationManager.AppSettings["RemoteDocServicePath"];
                        remotePath = System.IO.Path.Combine(remotePath, oldFileName);
                        var tmpFile = new System.IO.FileInfo(publicPath + "anag-" + customerId + "\\" + oldFileName);

                        try
                        {
                            if (!tmpFile.Exists)
                            {
                                var sr = new System.IO.FileStream(remotePath, System.IO.FileMode.Open);
                                long srLen = sr.Length;
                                byte[] buffer = new byte[srLen];

                                sr.Read(buffer, 0, buffer.Length);
                                var file = new System.IO.FileInfo(remotePath);
                                //file.Delete();

                                sr = new System.IO.FileStream(publicPath + "anag-" + customerId + "\\" + oldFileName, System.IO.FileMode.Create);
                                sr.Write(buffer, 0, buffer.Length);
                                sr.Close();

                                var copyedFile = new System.IO.FileInfo(publicPath + "anag-" + customerId + "\\" + oldFileName);

                                if (copyedFile.Exists)
                                {
                                    nomeFileBolletino = copyedFile.Name;
                                    pathPostalPayementForm_PDF = publicPath + "anag-" + customerId.ToString() + "\\" + nomeFileBolletino;
                                }
                                else
                                {
                                    //TODO: Gestire LOG e Errore --> Non esiste il file copiato
                                }
                            }
                            else
                            {
                                nomeFileBolletino = tmpFile.FullName;
                                pathPostalPayementForm_PDF = nomeFileBolletino;

                                try
                                {
                                    var file = new System.IO.FileInfo(remotePath);
                                    file.Delete();
                                }
                                catch
                                {

                                }
                            }

                        }
                        catch (Exception e)
                        {
                            throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_MAIL_PSTPYMFORM_NOT_CREATED, e);
                        }
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_MAIL_PSTPYMFORM_NOT_CREATED);
                    }
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_MAIL_PSTPYMFORM_NOT_CREATED, e);
            }
            return System.IO.Path.GetFileName(pathPostalPayementForm_PDF);
        }

        //INIZIO Nuova gestione 

        string separator = "----------------------------------------------" + System.Environment.NewLine;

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

        private string GetStringOrderDetails(List<DTO.ProductInfo> listOfProducts, int duration){

            //Recupero l'ordine inserito            
            List<string> orderRows = new List<string>();

            var articlesLinuxActivation = new int[] { 899 }; // unfortunately we don't have more elegant way to do it...

            //VERSIONE CON JSON
            System.Text.RegularExpressions.Regex objRegExp = new System.Text.RegularExpressions.Regex("<(.|\n)+?>");
            foreach (DTO.ProductInfo product in Parameter.ListOfProducts)
            {
                foreach (DTO.ArticleInfo article in product.Articles.ListOfArticles)
                {
                    if(article.IsRenew == true && article.Duration == 0) { continue; } //Only upgrade case

                    //Commentended because is an incomprensible behaviours
                    //var articleQuantity = article.TotalQuantity == 0 ? article.Quantity : article.TotalQuantity;
                    var articleQuantity = article.Quantity;
                    for (int i = 1; i <= articleQuantity; i++)
                    {
                        string textCosto = "";
                        //Gestione testo costo
                        if (!articlesLinuxActivation.Contains(article.ProductID) && article.PricesByTypeSingleQuantity(DTO.PaymentTypes.Monthly) > 0 && article.PricesByTypeSingleQuantity(DTO.PaymentTypes.OneTime) > 0)
                        {
                            textCosto = (article.isServerArticle()) ?
                                "Costo mensile a server: " + objRegExp.Replace(FormatPrice(article.PricesByTypeSingleQuantity(DTO.PaymentTypes.Monthly)), "") + " | " + objRegExp.Replace(FormatPrice(article.PricesByTypeSingleQuantity(DTO.PaymentTypes.OneTime)), "") + " Euro + iva" :
                                "Costo mensile: " + objRegExp.Replace(FormatPrice(article.PricesByTypeSingleQuantity(DTO.PaymentTypes.Monthly)), "") + " | " + objRegExp.Replace(FormatPrice(article.PricesByTypeSingleQuantity(DTO.PaymentTypes.OneTime)), "") + " Euro + iva";
                        }
                        else if (!articlesLinuxActivation.Contains(article.ProductID) && article.PricesByTypeSingleQuantity(DTO.PaymentTypes.Monthly) > 0 && article.PricesByTypeSingleQuantity(DTO.PaymentTypes.OneTime) == 0)
                        {
                            textCosto = (article.isServerArticle()) ?
                                "Costo mensile a server: " + objRegExp.Replace(FormatPrice(article.PricesByTypeSingleQuantity(DTO.PaymentTypes.Monthly)), "") + " Euro + iva" :
                                "Costo mensile: " + objRegExp.Replace(FormatPrice(article.PricesByTypeSingleQuantity(DTO.PaymentTypes.Monthly)), "") + " Euro + iva";
                        }
                        else if (articlesLinuxActivation.Contains(article.ProductID))
                        {
                            textCosto = "Costo attivazione: " + objRegExp.Replace(FormatPrice(article.PricesByTypeSingleQuantity(DTO.PaymentTypes.OneTime)), "") + " Euro + iva";
                        }
                        else if (article.PricesByTypeSingleQuantity(DTO.PaymentTypes.Monthly) == 0 && article.PricesByTypeSingleQuantity(DTO.PaymentTypes.OneTime) > 0)
                        {
                            textCosto = "Costo attivazione: " + objRegExp.Replace(FormatPrice(article.PricesByTypeSingleQuantity(DTO.PaymentTypes.OneTime)), "") + " Euro + iva";
                        }
                        else
                        {
                            textCosto = "Costo mensile: " + objRegExp.Replace(FormatPrice(article.PricesByTypeSingleQuantity(DTO.PaymentTypes.Monthly)), "") + " Euro + iva";
                        }

                        orderRows.Add(separator + "<br/>" + objRegExp.Replace(System.Net.WebUtility.HtmlDecode(article.Description), "") + "<br/>" + textCosto + "<br/>" + separator + "<br/>");
                    }
                }
            }

            //Apply discounts  
            if(Parameter.DiscountApplied != null && Parameter.DiscountApplied.Any())
            {
                foreach (var discount in Parameter.DiscountApplied.Where(d=>d.IsTotalDiscount == false))
                {
                    var textProductDiscount = discount.DiscountProductName;
                    var textDiscountPrice = string.Format("Sconto Mensile: -{0} Euro", FormatPrice(discount.DiscountAmount / duration));
                    
                    orderRows.Add(separator + "<br/>" + textProductDiscount + "<br/>" + textDiscountPrice + "<br/>" + separator + "<br/>");
                }
            }

            string strOrderRows = "";

            for (int j = 0; j < orderRows.Count; j++)
            {
                strOrderRows += orderRows[j];
            }

            strOrderRows = strOrderRows.Replace("–", "-");
            strOrderRows = strOrderRows.Replace(Convert.ToChar(147).ToString(), "\"\"");

            return strOrderRows;
        }

        private bool GenarateMail(int orderId, int customerId, string pdfFileName, string pathAnag, int? serverID)
        {            
            bool isMailOk = false;
            bool isRenewal = Parameter.IsRenewal;
            bool isUpgradeOnly = false;
                        
            string login = "";

            try
            {

                if (isRenewal)
                {
                    if (Parameter.Duration <= 0) //Only Upgrade
                    {
                        isUpgradeOnly = true;
                    }
                }

                //Get Customer Data           
                var customerData = GetAnagraficaDetails(customerId);
            
                if (!string.IsNullOrEmpty(ContextUserName))
                {
                    login = ContextUserName;
                }
                else
                    throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_GET_LOGIN);                
                
                //Calculate articles costs
                decimal totalMonthlyPrice = 0;
                decimal totalOneTimePrice = 0;
                int Duration = 0;
                decimal additionalRenewalPrice = 0;

                foreach (var article in Parameter.ListOfProducts[0].Articles.ListOfArticles)
                {                    
                    var articleTotalQuantity = article.Quantity;
                    totalMonthlyPrice += article.PricesByTypeSingleQuantity(DTO.PaymentTypes.Monthly) * article.Duration * articleTotalQuantity;
                    totalOneTimePrice += article.PricesByTypeSingleQuantity(DTO.PaymentTypes.OneTime) * article.Quantity;
                    additionalRenewalPrice += article.PricesByTypeSingleQuantity(DTO.PaymentTypes.OneTimeRenewAdditionalCost) * article.Quantity;                        
                    if (article.Duration > 0 && (Duration == 0 || article.Duration < Duration))
                    {
                        Duration = article.Duration;
                    }
                }

                //Built the order details string
                //string strOrderRows = GetStringOrderDetails(Parameter.ListOfProducts, Duration);

                //Apply discounts
                if (Parameter.DiscountApplied != null && Parameter.DiscountApplied.Any(d=>d.IsTotalDiscount == false))
                {
                    totalMonthlyPrice -= Parameter.DiscountApplied.Sum(da => da.DiscountAmount);
                }

                decimal totalVoucherDiscount = 0;
                if (Parameter.VoucherDetails != null)
                {                
                    totalVoucherDiscount = Parameter.VoucherDetails.TotalDiscountAmount;
                }

                decimal totalOrderDiscount = 0;
                string totalDiscountDescr = null;
                if (Parameter.DiscountApplied != null && Parameter.DiscountApplied.Any(d => d.IsTotalDiscount == true))
                {
                    foreach (var totDisc in Parameter.DiscountApplied.Where(d => d.IsTotalDiscount == true))
                    {
                        totalDiscountDescr += string.Format("{0}: -{1} euro + IVA  ", totDisc.DiscountProductName, FormatPrice(totDisc.DiscountAmount));
                        totalOrderDiscount += totDisc.DiscountAmount;
                    } 
                }

                //Fix for alignment with FE calc                
                decimal totalWithoutVatPrice = totalMonthlyPrice + totalOneTimePrice + additionalRenewalPrice - totalVoucherDiscount - totalOrderDiscount;
                decimal totalVatPrice = VatValuePrice(totalWithoutVatPrice);
                decimal totalMontlyPricePerMonth = (Duration != 0) ? totalMonthlyPrice / Duration : 0;

                var recipients = new List<NTF.Recipient>
                {
                    new NTF.Recipient(customerData.Email, NTF.AddressTypes.Mail)
                };


                if (isUpgradeOnly)
                {
                    var parameters = new List<NTF.Parameter>
                    {
                        new NTF.Parameter("ORDERID", orderId),
                        new NTF.Parameter("LOGIN", login),
                        new NTF.Parameter("SERVERNAME", Parameter.ServerName),
                        new NTF.Parameter("EXPIRATIONDATE", Parameter.ExpirationDate.HasValue ? Parameter.ExpirationDate.Value.ToString("dd/MM/yyyy") : ""),
                        new NTF.Parameter("ADJUSTUPGDURATION", Parameter.AdjustUpgradeDuration.ToString()),
                        new NTF.Parameter("ACTIVATIONUPGACC", FormatPrice(totalOneTimePrice + additionalRenewalPrice)),
                        new NTF.Parameter("TOTALWITHVAT", FormatPrice(totalVatPrice)),
                    };

                    NTF.NotificationsCaller.SendNotification(
                        serviceType: NTF.ServiceTypes.DCSERVICE,
                        notificationType: NTF.NotificationTypes.ConfUpgradeOrdine,
                        recipients: recipients,
                        parameters: parameters,
                        languageIsoCode: "it"
                    );
                }
                else
                {
                    var parameters = new List<NTF.Parameter>
                    {
                        new NTF.Parameter("ACTIVATION", FormatPrice(totalOneTimePrice)),
                        new NTF.Parameter("LOGIN", login),
                        new NTF.Parameter("MONTHS", Duration.ToString()),
                        new NTF.Parameter("ORDERID", orderId),
                        new NTF.Parameter("PARTIALTOT", FormatPrice(totalMontlyPricePerMonth)),
                        new NTF.Parameter("TOTAL", FormatPrice(totalMonthlyPrice + totalOneTimePrice - totalOrderDiscount)),
                        new NTF.Parameter("TOTALDISCOUNT_SECTION", totalOrderDiscount > 0 ? "TRUE" : "FALSE"),
                        new NTF.Parameter("TOTALDISCOUNT", totalDiscountDescr),
                        new NTF.Parameter("TOTALWITHOUTVAT", FormatPrice(totalWithoutVatPrice)),
                        new NTF.Parameter("TOTALWITHVAT", FormatPrice(totalVatPrice)),
                        new NTF.Parameter("TOTMONTHS", FormatPrice(totalMonthlyPrice)),
                        new NTF.Parameter("VOUCHERDISCOUNT_SECTION", Parameter.VoucherDetails != null ? "TRUE" : "FALSE"),
                        new NTF.Parameter("VOUCHERDISCOUNT", FormatPrice(totalVoucherDiscount)),
                    };

                    if (isRenewal)
                    {
                        parameters.Add(new NTF.Parameter("SERVERNAME", Parameter.ServerName));
                        parameters.Add(new NTF.Parameter("ADJUSTRENEWALPRICE_SECTION", additionalRenewalPrice > 0 ? "TRUE" : "FALSE"));
                        parameters.Add(new NTF.Parameter("ADJUSTRENEWALPRICE", FormatPrice(additionalRenewalPrice)));
                    }

                    NTF.NotificationsCaller.SendNotification(
                        serviceType: NTF.ServiceTypes.DCSERVICE,
                        notificationType: isRenewal ? 
                            NTF.NotificationTypes.ConfRinnovoOrdine : 
                            NTF.NotificationTypes.ConfPrimoOrdine,
                        recipients: recipients,
                        parameters: parameters,
                        languageIsoCode: "it"
                    );
                }

            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SEND_MAIL_FAILED, e);
            }

            return isMailOk;
        }

        //FINE Nuova gestione 
        
        #endregion

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailForOrder(DTO.SendMailForOrderInfo parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                //Create public\anag folder
                string publicPath = ConfigurationManager.AppSettings["public.path"];
                string localPathAnag = publicPath + "anag-" + Parameter.CustomerID.ToString();
                CreateFolder(localPathAnag);

                //Genero SEMPRE il bollettino premarcato 
                string retPdfFileName = "";
                if (Convert.ToBoolean(ConfigurationManager.AppSettings["generate.postal.payment.form"]))
                {
                    retPdfFileName = GeneratePostalPaymentForm(Parameter.IDOrder, Parameter.CustomerID);
                }

                if (!retPdfFileName.Equals("") || !Convert.ToBoolean(ConfigurationManager.AppSettings["generate.postal.payment.form"]))
                {
                    GenarateMail(Parameter.IDOrder, Parameter.CustomerID, retPdfFileName, localPathAnag, Parameter.ServerID);                    
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_MAIL_PSTPYMFORM_NOT_CREATED);
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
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
