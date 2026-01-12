using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceTypeInfo
    {
        public int TypeId { get; set; }
        public FiberServiceType Type { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int DefaultContractDurationMonths { get; set; }
        public bool IsMise { get; set; }
        public bool IsVoiceIncluded { get; set; }
        public bool IsStaticIpv4Included { get; set; }
        public int? InitialVoiceProfileId { get; set; }
    }
}