
using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.SslCertificate
{
    public class EnqueueSslCertificatesRenewBulkFromFile
    {
        public string ProcessId { get; set; }
        public string DomainName { get; set; }
        public bool SkipCustomerEmailNotification { get; set; }
        public bool SkipUpdateExpireDate { get; set; }
        public string UserIns { get; set; }    
    }
}