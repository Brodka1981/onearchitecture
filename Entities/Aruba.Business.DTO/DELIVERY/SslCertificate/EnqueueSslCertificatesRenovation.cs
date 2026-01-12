
namespace Aruba.Business.DTO.SslCertificate
{
    public class EnqueueSslCertificatesRenovation
    {
        public string ProcessId { get; set; }
        public string CompanyCode { get; set; }
        public string DomainName { get; set; }
        public int ServiceID { get; set; }
        public bool SkipCustomerEmailNotification { get; set; }
        public bool SkipUpdateExpireDate { get; set; }
        public string UserIns { get; set; }

        public string TipoRinnovo { get; set; }

    }
}