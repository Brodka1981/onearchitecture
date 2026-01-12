namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateCARequest
    {
        public int ServiceID { get; set; }

        public string DomainName { get; set; }

        public string Certificate_CN { get; set; }
        public string Certificate_CSR { get; set; }

        public string Admin_Email { get; set; }
        public string User_Email { get; set; }

        public string CompanyCode { get; set; }
        public string CustomerCode { get; set; }
    }

    public class SslCertificateCARequestRenew : SslCertificateCARequest
    {
        public string CA_Certificate_ID { get; set; }

        public bool Rekeying { get; set; }
    }
}
