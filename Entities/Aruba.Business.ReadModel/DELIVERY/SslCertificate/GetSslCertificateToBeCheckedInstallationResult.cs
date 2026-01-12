using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class GetSslCertificateToBeCheckedInstallationResult
    {
        public List<GetSslCertificateToBeCheckedInstallationItem> CertificatesToBeCheckedInstallation;
    }

    public class GetSslCertificateToBeCheckedInstallationItem
    {
        public int LogId { get; set; }
        public DateTime? StartTime { get; set; }
        public int? OldServiceId { get; set; }
        public int? NewServiceId { get; set; }
        public string DomainName { get; set; }
        public int? OrderId { get; set; }
        public bool? HasInstallation { get; set; }
        public bool? DomainExpiredOrNotValidOrder { get; set; }
        public string ObjectSerialized { get; set; }
        public bool HasError { get; set; }
        public string Error { get; set; }
        public bool Checked { get; set; }
    }
}
