using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.DTO.SslCertificate
{
    public class GetSslCertificateInstallServiceHostingType
    {
        public string DomainName { get; set; }
        public string DomainName_Install { get; set; }

        public string ProvisioningDomainIP { get; set; }

        public string UnprovisioningIpAddress { get; set; }
        public SslCertificateInstallServiceHostingType HostingType { get; set; }
    }
}
