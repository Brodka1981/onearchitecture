using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslCertificateInstallServiceActivatingResult
    {
        public int ServiceID_Install { get; set; }

        public SslCertificateInstallServiceHostingType HostingType { get; private set; }
        
    }
}
