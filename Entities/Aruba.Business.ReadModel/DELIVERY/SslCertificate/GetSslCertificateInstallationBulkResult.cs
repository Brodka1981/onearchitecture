
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class GetSslCertificateInstallationBulkResult
    {
        public SslCertificateInstallService[] SslCertificateInstallServices { get; set; }

        public class SslCertificateInstallService
        {
            public string CustomerCode { get; set; }
            public string CompanyCode { get; set; }
            public int ServiceID { get; set; }
            public string DomainName { get; set; }
            public SslCertificateServiceStatus SslCertificateServiceStatus { get; set; }           
            public string DomainName_Install { get; set; }
            public SslCertificateInstallServiceStatus SslCertificateInstallServiceStatus { get; set; }
            public SslCertificateInstallServiceHostingType SslCertificateInstallServiceHostingType { get; set; }
       
        }
    }
}
