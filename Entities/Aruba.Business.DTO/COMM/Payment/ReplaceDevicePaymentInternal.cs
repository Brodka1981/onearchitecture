using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class ReplaceDevicePaymentInternal : ReplaceDevicePayment
    {
        public ReplaceDevicePaymentInternal()
        {
        }

        public ReplaceDevicePaymentInternal(ReplaceDevicePayment model)
        {
            SourceDeviceId = model.SourceDeviceId;
            SourceDeviceType = model.SourceDeviceType;
            DestinationDeviceId = model.DestinationDeviceId;
            DestinationDeviceType = model.DestinationDeviceType;
            IsNewDestinationDevice = model.IsNewDestinationDevice;
        }

        public int? Company { get; set; }
        public string UserLogin { get; set; }
        public UserType UserType { get; set; }
        public string AddressIp { get; set; }
        public string CerberoToken { get; set; }
    }
}
