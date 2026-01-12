using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class CloudDcsSetAutoRenewParameter
    {
        public int? Id { get; set; }
        public bool? EnableAutoRenew { get; set; }
        public int? FrequencyDuration { get; set; }
        public int? DeviceId { get; set; }
        public DeviceType? DeviceType { get; set; }
    }

}
