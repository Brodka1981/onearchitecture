using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class EnqueueSslCertificatesBulkInstallationFromFileResult : SslCertificateInstallationsResult
    {
        public EnqueueSslCertificatesBulkInstallationFromFileResult()
        {
            this.DomainErrorMessages = new Dictionary<string, string>();
        }       

        public Dictionary<string, string> DomainErrorMessages { get; set; }
        public int InstallServiceCount { get; set; }
    }      
}