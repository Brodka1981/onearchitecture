namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateReactivation
    {
        public string CompanyCode { get; set; }
        public string CustomerCode { get; set; }

        public string DomainName { get; set; }
    }

    public class SslCertificateReactivationAsync : SslCertificateReactivation
    {
        public int ServiceID { get; set; }
        public string CA_Certificate_ID { get; set; }
    }
}
