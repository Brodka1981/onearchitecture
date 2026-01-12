using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class GetExpiringSslCertificateServicesResult
    {
        public ExpiringSslCertificateServices[] SslCertificateServices { get; set; }

        public class ExpiringSslCertificateServices
        {
            public int ServiceID { get; set; }
            public string DomainName { get; set; }
            public string CustomerCode { get; set; }
            public string CompanyCode { get; set; }
            public Installation[] Installations { get; set; }

            public class Installation
            {
                public string DomainName { get; set; }
                public SslCertificateInstallServiceHostingType HostingType { get; set; }
            }
        }
        
    }
}
