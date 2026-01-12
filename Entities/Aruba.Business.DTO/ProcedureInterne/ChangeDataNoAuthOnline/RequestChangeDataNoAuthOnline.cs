using System;
namespace Aruba.Business.DTO
{

    public class RequestChangeDataNoAuthOnline
    {
        public string DossierType { get; set; }
        public string SalesChannel { get; set; }
        public RequestChangeDataNoAuthOnlineSubject Subject { get; set; }
        public string Pec { get; set; }
        public bool? PecHolderIdentified { get; set; }
        public string Email { get; set; }
        public string MobilePhone { get; set; }
        public string NewEmail { get; set; } = string.Empty;
        public DateTime? NewEmailValidationUtcDate { get; set; }
        public string NewMobilePhone { get; set; } = string.Empty;
        public DateTime? NewMobilePhoneValidationUtcDate { get; set; }
        public string NewOtpSerialNumber { get; set; } = string.Empty;
        public DateTime? NewOtpValidationUtcDate { get; set; }
    }
}