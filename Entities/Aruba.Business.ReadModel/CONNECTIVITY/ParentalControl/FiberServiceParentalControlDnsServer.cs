using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceParentalControlDnsServer
    {
        public int DnsServerId { get; set; }
        public string PrimaryIpv4Address { get; set; }
        public string SecondaryIpv4Address { get; set; }
        public string PrimaryIpv6Address { get; set; }
        public string SecondaryIpv6Address { get; set; }
        public List<int> FilterIds { get; set; }
    }
}