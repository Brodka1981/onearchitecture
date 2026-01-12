
namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificatesRenovation
    {
        public bool SkipCustomerEmailNotification { get; set; }
        public bool SkipUpdateExpireDate { get; set; }
        public string UserIns { get; set; } = "AutomaticRenewSSL";
    }
}