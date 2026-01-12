using System;

namespace Aruba.Business.ReadModel
{
    public class CertifiedDomainInfo
    {
        public int CustomerID { get; set; }
        public string DomainName { get; set; }
        public bool IsCertified { get; set; }
        public int? DomainCertificationTypeID { get; set; }
        public DateTime? CreatedOnUtc { get; set; }
        public DateTime? ExpiresOnUtc { get; set; }
    }
}