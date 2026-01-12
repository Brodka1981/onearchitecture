using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateInstallationBulk
    {
        public DateTime? FromProvisioningOnUtc { get; set; }
        public DateTime? ToProvisioningOnUtc { get; set; }
        public SslCertificateInstallServiceStatus? SslCertificateInstallServiceStatus { get; set; }
        public SslCertificateInstallServiceHostingType? SslCertificateInstallServiceHostingType { get; set; }

        public bool SkipCustomerEmailNotification { get; set; }

        public string ReportEmailAddress { get; set; }

        public string UserIns { get; set; }
    }

}
