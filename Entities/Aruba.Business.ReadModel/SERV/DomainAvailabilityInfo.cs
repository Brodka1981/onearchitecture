using System;

namespace Aruba.Business.ReadModel
{
    public class DomainAvailabilityInfo
    {
        public string DomainName { get; set; }
        public bool IsAvailable { get; set; }
        public string[] AlternateDomainNames { get; set; }
    }
}