namespace Aruba.Business.ReadModel.SslCertificate
{
    public class GetExpiredSslDomainsToRevokeResult
    {
        public int CertificateServiceID { get; set; }
        public string CertificateDomainName { get; set; }
    }
}
