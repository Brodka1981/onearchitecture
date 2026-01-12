using System;

namespace Aruba.Business.ReadModel
{
    public class DomainCertificationServiceInfo : ServiceInfo
    {
        public string DomainName { get; set; }
        public string DomainTld { get; set; }
        public int DomainCertificationTypeID { get; set; }
    }
}