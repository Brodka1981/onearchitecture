
namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateCARequestVerification
    {
        public int ServiceID { get; set; }

        public string DomainName { get; set; }

        public int CSR_ID { get; set; }

        public string CA_Certificate_Request_ID { get; set; }      
    }
}
