using System;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslCertificateInstallData
    {
        public int ServiceID { get; set; }
        public string DomainInstall { get; set; }
        public int SslCertificateInstallServiceStatusID { get; set; }
        public int SslCertificateInstallServiceHostingTypeID { get; set; }
        public string HostyngType { get; set; }
        public DateTime ProvisioningOnUtc { get; set; }
        public int? ParentServiceID { get; set; }
        public string DomainName { get; set; }
        public string Certificate_SerialNumber { get; set; }
        public string ErrorMessage { get; set; } = "";
    }

}
