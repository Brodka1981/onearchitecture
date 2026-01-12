using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslInstallationInfoResult
    {
        public SslCertificateInstallServicesResult CertificateInstallation { get; set; }
        public SslCertificateServicesResult CertificateService { get; set; }
    }
}
