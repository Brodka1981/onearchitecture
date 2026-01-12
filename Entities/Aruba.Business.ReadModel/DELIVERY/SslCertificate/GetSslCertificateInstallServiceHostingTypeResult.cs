using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class GetSslCertificateInstallServiceHostingTypeResult
    {      
        public SslCertificateInstallServiceHostingType HostingType { get;  set; }
        public string DomainName_Install { get; set; }
    }
}
