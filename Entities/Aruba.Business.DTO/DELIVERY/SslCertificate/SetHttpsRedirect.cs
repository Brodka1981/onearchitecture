using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SetHttpsRedirect
    {
        public string DomainName { get; set; }

        public int ServiceID_Install { get; set; }
        public string DomainName_Install { get; set; }

        public SslCertificateInstallServiceHostingType HostingType { get; set; }
        public string ProvisioningIpAddress { get; set; }

        public bool Enabled { get; set; }
    }
}
