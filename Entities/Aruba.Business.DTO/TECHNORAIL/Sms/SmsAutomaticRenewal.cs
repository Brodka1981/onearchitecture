using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class SmsAutomaticRenewal
    {
        public int ServiceId { get; set; }
        public DeviceType? DeviceType { get; set; }
        public int? DeviceId { get; set; }
        public bool Enable { get; set; }
        public int? AutoRenewLimit { get; set; }
        public int? IDVarianteArticolo { get; set; }
    }
}