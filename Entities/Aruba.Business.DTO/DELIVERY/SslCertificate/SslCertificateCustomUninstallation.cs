using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateCustomUninstallation
    {
        public string DomainName { get; set; }
        public string TargetIpAddress { get; set; }
        public SslCertificateInstallServiceHostingType HostingType { get; set; }
    }
}
