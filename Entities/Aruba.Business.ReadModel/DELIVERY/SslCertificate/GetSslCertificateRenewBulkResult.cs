
namespace Aruba.Business.ReadModel.SslCertificate
{
    public class GetSslCertificateRenewBulkResult
    {
        public SslCertificateService[] SslCertificateServices { get; set; }

        public class SslCertificateService
        {
            public int ServiceID { get; set; }
            public string DomainName { get; set; }
            public string CustomerCode { get; set; }
            public string CompanyCode { get; set; }
        }
    }
}
