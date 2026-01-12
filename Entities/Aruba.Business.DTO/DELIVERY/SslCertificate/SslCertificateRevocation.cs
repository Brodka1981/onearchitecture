using System;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateRevocation
    {
        public string CompanyCode { get; set; }
        public string CustomerCode { get; set; }

        public int ServiceID { get; set; }

        // Reference value on message broker only
        public string DomainName { get; set; }

        public string Notes { get; set; }
        public string UserIns { get; set; }

        public string UserIpAddress { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIva { get; set; }
        public string Email { get; set; }

        public bool SkipEmailNotification { get; set; }
    }

    public class SslCertificateRevocationAsync : SslCertificateRevocation
    {
        public string CA_Certificate_ID { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
    }
}
