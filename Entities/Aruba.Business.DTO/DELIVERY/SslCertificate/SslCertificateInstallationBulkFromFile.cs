namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateInstallationBulkFromFile
    {
        public bool SkipCustomerEmailNotification { get; set; }

        public string UserIns { get; set; }

        public string[] DomainsNames { get; set; }
    }
}
