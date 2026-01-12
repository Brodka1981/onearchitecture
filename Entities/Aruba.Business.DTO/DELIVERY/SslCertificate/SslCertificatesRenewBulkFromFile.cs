namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificatesRenewBulkFromFile
    {
        public bool SkipCustomerEmailNotification { get; set; }
        public bool SkipUpdateExpireDate { get; set; }
        public string UserIns { get; set; }

        public string[] DomainsNames { get; set; }
    }
}
