using System;

namespace Aruba.Provisioning.Gateway.DTO
{
    public class DomainAvailabilityResponse
    {
        public string DomainName { get; set; }
        public bool IsAvailable { get; set; }
        public string[] AlternateDomainNames { get; set; }
    }
}