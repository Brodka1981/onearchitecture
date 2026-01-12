using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslCertificateToHistoryResult
    {
        public HistorizedInstallation[] HistorizedInstallations { get; set; }

        public class HistorizedInstallation
        {
            public string DomainName { get; set; }
            public Enums.SslCertificateInstallServiceHostingType HostingType { get; set; }
            public Enums.SslCertificateInstallServiceStatus Status { get; set; }
        }
    }
}
