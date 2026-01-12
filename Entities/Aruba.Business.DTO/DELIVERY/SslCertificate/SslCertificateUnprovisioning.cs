using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateUnprovisioning
    {
        public int ServiceID_Uninstalling { get; set; }

        public string DomainName { get; set; }
        public string DomainName_Uninstalling { get; set; }

        public SslCertificateInstallServiceHostingType HostingType { get; set; }
        public string UnprovisioningIpAddress { get; set; }

        public string Certificate_SerialNumber { get; set; }
    }
}
