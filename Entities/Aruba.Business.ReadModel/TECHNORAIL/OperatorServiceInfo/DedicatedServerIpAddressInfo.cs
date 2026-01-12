namespace Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo
{
    public class DedicatedServerIpAddressInfo
    {
        public string IpAddress { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsFirewall { get; set; }
        public bool IsRemote { get; set; }
        public bool IsToRevoke { get; set; }
    }
}