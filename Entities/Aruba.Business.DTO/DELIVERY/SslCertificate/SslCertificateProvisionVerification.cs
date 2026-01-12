using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateProvisionVerification
    {
        public int ServiceID_Install { get; set; }

        public string DomainName { get; set; }
        public string DomainName_Install { get; set; }

        public SslCertificateInstallServiceHostingType HostingType { get; set; }

        public string Certificate_SerialNumber { get; set; }

        public string ProvisioningIpAddress { get; set; }
    }
}
