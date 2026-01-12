
namespace Aruba.Business.ReadModel
{
    public class FlazioExpiredDomainsResult
    {
        public int IdDominio { get; set; }
        public string GUID { get; set; }
        public string NomeDominio { get; set; }
        public string NomeDominioFlazio { get; set; }
        public int Status { get; set; }
        public System.DateTime DataScadenza { get; set; }
        public string Login { get; set; }
    }
}
