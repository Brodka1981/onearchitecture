using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceParentalControlSettingProcessingData
    {
        public string RadiusUserName { get; set; }
        public ConnectivityServiceStatus ConnectivityStatus { get; set; }
        public int? DnsServerId { get; set; }
        public string PrimaryIpv4Address { get; set; }
        public string SecondaryIpv4Address { get; set; }
        public string PrimaryIpv6Address { get; set; }
        public string SecondaryIpv6Address { get; set; }
    }
}