using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateProvisioning
    {
        public int ServiceID_Install { get; set; }

        public string DomainName { get; set; }
        public string DomainName_Installing { get; set; }
        
        public SslCertificateInstallServiceHostingType HostingType { get; set; }

        public string ProvisioningIpAddress { get; set; }

        public int CSR_ID { get; set; }

        public string Certificate_PEM { get; set; }
        public string Certificate_PFX { get; set; }
        public string Certificate_PFX_EXPORT_PASSWORD { get; set; }
        public bool IsRenew { get; set;  }
    }
}
