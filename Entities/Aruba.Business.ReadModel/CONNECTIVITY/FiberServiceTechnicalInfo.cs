using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceTechnicalInfo
    {
        public FiberServiceTechnology Technology { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public FiberServiceConnectionType ConnectionType { get; set; }
        public string ProviderBandwidthCode { get; set; }
        public string RadiusProfileCode { get; set; }
        public int? ProvisioningProfileId { get; set; }
        public string Pop { get; set; }
        public string Kit { get; set; }
        public int? Uvlan { get; set; }
        public int? Svlan { get; set; }
        public int? Cvlan { get; set; }
        public int? RadiusUserId { get; set; }
        public string ProviderDeviceCode { get; set; }
        public string ProviderConnectionTypeCode { get; set; }
        public string ProviderInterfaceCode { get; set; }
        public int? MaxDownloadMbps { get; set; }
        public int? MaxUploadMbps { get; set; }
    }
}