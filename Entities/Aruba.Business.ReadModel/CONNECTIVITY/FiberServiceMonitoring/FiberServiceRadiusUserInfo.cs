namespace Aruba.Business.ReadModel
{
    public class FiberServiceRadiusUserInfo
    {
        public string Username { get; set; }
        public string GroupName { get; set; }
        public string StaticIpv4Address { get; set; }
        public string StaticIpv6Address { get; set; }
        public bool IsCustomDnsSet { get; set; }
        public string PrimaryIpv4DnsAddress { get; set; }
        public string PrimaryIpv6DnsAddress { get; set; }
        public string SecondaryIpv4DnsAddress { get; set; }
        public string SecondaryIpv6DnsAddress { get; set; }
    }
}