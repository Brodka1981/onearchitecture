
namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslDomainsToRevokeResult
    {
        public int IdDominio { get; set; }
        public string NomeDominio { get; set; }
        public int Status { get; set; }
        public System.DateTime DataScadenza { get; set; }        
    }
}
