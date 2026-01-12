using System;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslInstallationsOnDomain
    {
        public int ServiceID { get; set; }
        public string DomainName { get; set; }
        public int SslCertificateInstallServiceStatusID { get; set; }
        public int SslCertificateInstallServiceHostingTypeID { get; set; }
        public string HostyngType { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
    }
}
