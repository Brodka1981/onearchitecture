using System;

namespace Aruba.Business.ReadModel.SslCertificate
{
    /// <summary>
    /// Keep this class lightweight!!!
    /// </summary>
    public class GetSslCertificateServicesWithItemSearchItem
    {
        public int ServiceID { get; set; }
        public int? ParentServiceID { get; set; }
        public string DomainName { get; set; }
        public int SslCertificateServiceStatusID { get; set; }
        public string GeneratingBy { get; set; }
        public System.DateTime GeneratingOnUtc { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
        public int? ServiceDeliveryStatusIssuesID { get; set; }
    }
}
