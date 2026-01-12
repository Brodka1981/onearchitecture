using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ESecurity
{
    public class OPSendMailForOrderESecurity : OperationBase<DTO.SendMailForESecurityOrderInfo, DTO.PostNotificationEvent, NullWorkflowOperationValidator<DTO.SendMailForESecurityOrderInfo>>
    {
        private readonly string _productCodeIndividual = ConfigurationManager.AppSettings["Spid.ProductCodeIndividual"];
        private readonly string _productCodeLegal = ConfigurationManager.AppSettings["Spid.ProductCodeLegal"];

        private DTO.SendMailForESecurityOrderInfo operationPar;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSendMailForOrderESecurity(DTO.SendMailForESecurityOrderInfo parameter) : base(parameter) { }        

        public override void Run()
        {
            var companyCode = "ARUBA";
            var brandCode = "Aruba";
            int languageId = 0;
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);

            //set NotificationTypeId
            int notificationTypeId = (int)Parameter.NotificationType;
                        
            var anagraphicData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(Parameter.CustomerID);

            if (anagraphicData == null || anagraphicData.Anagrafica == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CUSTOMERID_NOT_FOUND.AddPar(Parameter.CustomerID));
            }

            string customerLanguage = anagraphicData.DatiAggiuntivi != null ? anagraphicData.DatiAggiuntivi.CommLanguage : string.Empty;

            languageId = custReadModelInterface.GetLanguageIdByNotificationTypeId(customerLanguage, notificationTypeId);

            //Built deliveryData
            var notificationEvent = new DTO.PostNotificationEvent();
            notificationEvent.CompanyCode = companyCode;
            notificationEvent.BrandCode = brandCode;
            notificationEvent.NotificationTypeID = notificationTypeId;
            notificationEvent.DeliveryData = BuildDeliveryData(anagraphicData);
            var parameters = new List<DTO.PostNotificationEventParameter>()
            {
                new DTO.PostNotificationEventParameter() { Name = "ORDERID", Value = Parameter.OrderID },
                new DTO.PostNotificationEventParameter() { Name = "TOTAL", Value = Parameter.Total.ToString("N") },
                new DTO.PostNotificationEventParameter() { Name = "TOTALWITHVAT", Value = Utilities.VatValuePrice(Parameter.Total).ToString("N") },
                new DTO.PostNotificationEventParameter() { Name = "TOTALDISCOUNT_SECTION", Value = Parameter.TotalDiscount > 0 ? "TRUE" : "" },
                new DTO.PostNotificationEventParameter() { Name = "TOTALDISCOUNT", Value = Parameter.TotalDiscount > 0 ? Parameter.TotalDiscount.ToString("N") : null },
                new DTO.PostNotificationEventParameter() { Name = "ORDERDATE", Value = Parameter.OrderDate.ToString("dd/MM/yyyy") }                
            };

            parameters.AddRange(GetAdditionalParameters());

            notificationEvent.NotificationEventParameters = parameters;
            notificationEvent.Username = UserContext.UserName;
            notificationEvent.LanguageID = languageId;
            notificationEvent.OrderID = Parameter.MainOrderID;
            notificationEvent.ServiceID = Parameter.ServiceID;
            notificationEvent.UserID = Parameter.CustomerID;            

            Result = notificationEvent;
        }

        private List<DTO.PostDeliveryData> BuildDeliveryData(ReadModel.AnagraficaExtended anagraphicData)
        {
            var deliveryData = new List<DTO.PostDeliveryData>();
            deliveryData.Add(new DTO.PostDeliveryData
            {
                ChannelID = 1,
                Recipient = anagraphicData.Anagrafica.Email,
                ID = Guid.NewGuid()                
            });

            return deliveryData;
        }

        private List<DTO.PostNotificationEventParameter> GetAdditionalParameters()
        {
            var result = new List<DTO.PostNotificationEventParameter>();

            //Write detail Spid
            if ((Parameter.NotificationType == NotificationType.ESecurity_Spid_FirstOrder || Parameter.NotificationType == NotificationType.ESecurity_Spid_FirstOrderImport) && Parameter.SpidOrderResult != null)
            {
                result = new List<DTO.PostNotificationEventParameter>()
                {                    
                    new DTO.PostNotificationEventParameter() { Name = "IDENTITY_ORDERID", Value = Parameter.SpidOrderResult.IdentityOrderId.ToString() },
                    new DTO.PostNotificationEventParameter() { Name = "IDENTITY_TYPE", Value = Parameter.SpidOrderResult.IdentityType },
                    new DTO.PostNotificationEventParameter() { Name = "IDENTITY_DURATION", Value = Parameter.SpidOrderResult.IdentityDuration.ToString() },
                    new DTO.PostNotificationEventParameter() { Name = "IDENTITY_PRICE_WITHOUTVAT", Value = Parameter.SpidOrderResult.IdentityPrice.ToString("N") },
                    new DTO.PostNotificationEventParameter() { Name = "DE_VISU_TYPE_SECTION", Value = Parameter.SpidOrderResult.IdentificationType },
                    new DTO.PostNotificationEventParameter() { Name = "DE_VISU_ORDERID", Value = Parameter.SpidOrderResult.DeVisuOrderId.HasValue ? Parameter.SpidOrderResult.DeVisuOrderId.Value.ToString() : "" },
                    new DTO.PostNotificationEventParameter() { Name = "DE_VISU_PRICE_WITHOUTVAT", Value = Parameter.SpidOrderResult.DeVisuPrice.HasValue ? Parameter.SpidOrderResult.DeVisuPrice.Value.ToString("N") : ""},
                    new DTO.PostNotificationEventParameter() { Name = "OTPDETAIL", Value = BuildCredentialDetail(Parameter.SpidOrderResult.OTPs,Parameter.SpidOrderResult.L3s, false, Parameter.SpidOrderResult.ProductCode, 0, Parameter.SpidOrderResult.IdentityDuration) },                 
                };
            }

            //Write detail Spid Upselling OTP
            if ((Parameter.NotificationType == NotificationType.ESecurity_Spid_UpsellingOTP|| Parameter.NotificationType == NotificationType.ESecurity_Spid_UpsellingOTPImport) && Parameter.SpidOrderResult != null)
            {
                int identityExpMonths = Parameter.SpidOrderResult.IdentityDuration;
                result = new List<DTO.PostNotificationEventParameter>()
                {                    
                    new DTO.PostNotificationEventParameter() { Name = "OTPDETAIL", Value = BuildCredentialDetail(Parameter.SpidOrderResult.OTPs, Parameter.SpidOrderResult.L3s, true, Parameter.SpidOrderResult.ProductCode, Parameter.SpidOrderResult.IdentityPrice, identityExpMonths) },                 
                };
            }

            //Write detail Spid Upselling DEVISU
            if (Parameter.NotificationType == NotificationType.ESecurity_Spid_UpsellingDeVisu && Parameter.SpidOrderResult != null)
            {
                result = new List<DTO.PostNotificationEventParameter>()
                {                    
                    
                };
            }

            return result;
        }

        private string BuildCredentialDetail(List<ESecuritySpidOtpOrderInternalResult> OTPs, List<ESecuritySpidL3OrderInternalResult> L3s, bool DurationInMonth, string IdentityProductCode, decimal IdentityPrice, int IdentityDuration)
        {
            var strDetail = new StringBuilder();

            if (OTPs == null && L3s == null) return string.Empty;

            strDetail.Append(BuildOtpsDetail(OTPs, DurationInMonth, IdentityProductCode, IdentityPrice, IdentityDuration));

            strDetail.Append(BuildL3sDetail(L3s, DurationInMonth));

            return strDetail.ToString();
        }


        private string BuildOtpsDetail(List<ESecuritySpidOtpOrderInternalResult> OTPs, bool DurationInMonth, string IdentityProductCode, decimal identityPrice, int IdentityDuration)
        {
            var strDetail = new StringBuilder();

            if (OTPs == null) return string.Empty;

            if (OTPs.Any())
            {
                foreach (var otp in OTPs)
                {
                    string artDesc = string.Empty;
                    int otpDurationInMonths = 0;
                    decimal price = otp.Price;
                    if (otp.OtpType.ToUpper().Equals("SPID OTP MOBILE"))
                    {   //OTP Mobile has durantion specified in months                        
                        otpDurationInMonths = otp.Duration;
                        if (DurationInMonth)
                        {   // DurationInMonth is set only for renew upgrade order: it must add identity costs 
                            price = price + identityPrice;
                            artDesc = IdentityProductCode.Equals(_productCodeLegal) ? "Aruba ID Business + " : "Aruba ID Cittadino + ";
                            //Must use the identity duration: Otp Mobile duration could be greater
                            otpDurationInMonths = IdentityDuration;
                        }
                    }
                    else
                    {   //other OTP types has duration specified in years
                        otpDurationInMonths = otp.Duration * 12;
                    }

                    strDetail.AppendFormat("ID ordine: {0} <br/>", otp.OtpOrderId);
                    strDetail.AppendFormat("Articolo: {0}{1} <br/>", artDesc, otp.OtpType);
                    strDetail.AppendFormat("Quantità: {0} <br/>", otp.Quantity);
                    if (DurationInMonth)
                    { strDetail.AppendFormat("Durata: {0} mese/i <br/>", otpDurationInMonths); }
                    else
                    { strDetail.AppendFormat("Durata: {0} anno/i <br/>", otp.Duration); }
                    strDetail.AppendFormat("Prezzo: {0} euro iva esclusa <br/>", price.ToString("N"));                    
                    strDetail.Append("<br/>");
                }

                if (Parameter.ShippingPrice.HasValue)
                {
                    strDetail.AppendFormat("Costo spedizione: {0} euro iva esclusa <br/> <br/>", Parameter.ShippingPrice.Value.ToString("N"));
                }
                
            }     

            return strDetail.ToString();
        }

        private string BuildL3sDetail(List<ESecuritySpidL3OrderInternalResult> L3s, bool DurationInMonth)
        {
            var strDetail = new StringBuilder();

            if (L3s == null) return string.Empty;

            if (L3s.Any())
            {
                foreach (var l3 in L3s)
                {
                    strDetail.AppendFormat("ID ordine: {0} <br/>", l3.L3OrderId);
                    strDetail.AppendFormat("Articolo: {0} <br/>", l3.L3Type);
                    strDetail.AppendFormat("Quantità: {0} <br/>", l3.Quantity);
                    if (DurationInMonth)
                    { strDetail.AppendFormat("Durata: {0} mese/i <br/>", l3.Duration * 12); }
                    else
                    { strDetail.AppendFormat("Durata: {0} anno/i <br/>", l3.Duration); }
                    strDetail.AppendFormat("Prezzo: {0} euro iva esclusa <br/>", l3.Price.ToString("N"));
                    strDetail.Append("<br/>");
                }

                //if (Parameter.ShippingPrice.HasValue)
                //{
                //    strDetail.AppendFormat("Costo spedizione: {0} euro iva esclusa <br/>", Parameter.ShippingPrice.Value.ToString("N"));
                //}

            }

            return strDetail.ToString();
        }

        public override void Reverse()
        {

        }
        
    }
}
