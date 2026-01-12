using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslInstallationInfo
    {
        public string DomainName { get; set; }
        public string TargetIpAddress { get; set; }
        public SslCertificateInstallServiceHostingType HostingType { get; set; }

    }
}
