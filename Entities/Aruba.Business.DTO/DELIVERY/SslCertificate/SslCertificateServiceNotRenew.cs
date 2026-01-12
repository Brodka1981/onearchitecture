
namespace Aruba.Business.DTO.SslCertificate
{
    public class SslCertificateServiceNotRenew
    {
        public int ServiceID { get; set; }
        public bool NotRenew { get; set; }
        public string Operator { get; set; }
        public string Notes { get; set; }
    }
}
