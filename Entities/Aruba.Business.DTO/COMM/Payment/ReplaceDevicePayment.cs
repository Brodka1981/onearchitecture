using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class ReplaceDevicePayment
    {
        public DeviceType SourceDeviceType { get; set; }
        public int SourceDeviceId { get; set; }
        public DeviceType DestinationDeviceType { get; set; }
        public int DestinationDeviceId { get; set; }
        public bool IsNewDestinationDevice { get; set; }
    }
}
