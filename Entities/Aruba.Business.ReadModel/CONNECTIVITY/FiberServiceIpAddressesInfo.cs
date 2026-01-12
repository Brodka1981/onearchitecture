namespace Aruba.Business.ReadModel
{
    public class FiberServiceIpAddressesInfo
    {
        public string Ipv4Address { get; set; }
        public string Ipv6Address { get; set; }
        public bool IsIpv4AddressStatic { get; set; }
        public bool IsIpv6AddressStatic { get; set; }
    }
}