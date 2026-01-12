using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class GetSslCertificateInstallationBulkPreviewPagedResult
    {
        public int Count { get; set; }
        public SslCertificateInstallService[] SslCertificateInstallServices { get; set; }

        public class SslCertificateInstallService
        {
            public string DomainName_Install { get; set; }

            public SslCertificateServiceStatus SslCertificateServiceStatus { get; set; }
            public SslCertificateInstallServiceStatus SslCertificateInstallServiceStatus { get; set; }

            public SslCertificateInstallServiceHostingType SslCertificateInstallServiceHostingType { get; set; }

            public DateTime ProvisioningOnUtc { get; set; }
        }
    }
}
