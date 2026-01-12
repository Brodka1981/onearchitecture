using System;

namespace Aruba.Business.ReadModel.SslCertificate
{
    [Serializable]
    public class SslCertificateInstallationBulkResult : SslCertificateInstallationsResult
    {
        public int InstallServiceCount { get; set; }
        public bool EmailSent { get; set; }
    }
}