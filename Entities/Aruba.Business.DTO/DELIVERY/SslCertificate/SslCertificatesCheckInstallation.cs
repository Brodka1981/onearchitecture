using Aruba.Business.ReadModel.SslCertificate;

namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificatesCheckInstallation
    {
    }

    public class SslCertificatesCheckInstallationAsync : SslCertificatesCheckInstallation
    {
        public GetSslCertificateToBeCheckedInstallationItem CertificateToBeCheckedInstallation { get; set; }
    }
}
