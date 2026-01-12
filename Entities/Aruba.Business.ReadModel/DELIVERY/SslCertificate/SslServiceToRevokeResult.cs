
namespace Aruba.Business.ReadModel.SslCertificate
{
    public class SslServiceToRevokeResult
    {
        public int ServiceID { get; set; }
        public string DomainName { get; set; }
        public bool SkipEmailNotification { get; set; }
        public string Notes { get; set; }
        public string UserIns { get; set; }
    }
}