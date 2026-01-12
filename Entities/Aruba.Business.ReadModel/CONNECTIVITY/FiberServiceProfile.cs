using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceProfile
    {
        public int ProfileId { get; set; }
        public string OFProfile { get; set; }
        public string RadiusProfile { get; set; }
        public FiberServiceType FiberType { get; set; }
        public string FiberTypeCode { get; set; }
        public string AreaCode { get; set; }
        public int UserVlan { get; set; }
        public string[] MultiCos { get; set; }
        public bool IsActive { get; set; }
        public FiberServiceAdditionalServiceType? ExtraBandwidthAdditionalServiceType { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public FiberServiceConnectionType ConnectionType { get; set; }
        public FiberServiceConnectionTypeVariant? ConnectionTypeVariant { get; set; }
    }
}