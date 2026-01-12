using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO.SslCertificate
{
    public class GetSslCertificateInstallationBulkQuery
    {
        public DateTime? FromProvisioningOnUtc { get; set; }
        public DateTime? ToProvisioningOnUtc { get; set; }
        public SslCertificateInstallServiceStatus? SslCertificateInstallServiceStatus { get; set; }
        public SslCertificateInstallServiceHostingType? SslCertificateInstallServiceHostingType { get; set; }
    }

}
