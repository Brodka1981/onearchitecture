using System;

namespace Aruba.Business.ReadModel
{
    public class DomainServiceInfo : ServiceInfo
    {
        public string DomainName { get; set; }
        public string DomainTld { get; set; }
        public string AuthoritativeDNS1 { get; set; }
        public string AuthoritativeDNS2 { get; set; }
        public string AuthoritativeDNS3 { get; set; }
        public string AuthoritativeDNS4 { get; set; }
        public bool IsParked { get; set; }
    }
}