using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class AutomaticRenewal
    {
        public bool Exists { get; set; }
        public int? Company { get; set; }
        public ProductFamily ProductFamily { get; set; }
        public ServiceType ServiceType { get; set; }
        public int ServiceId { get; set; }
        public int Quantity { get; set; }
        public DeviceType DeviceType { get; set; }
        public int DeviceId { get; set; }
        public bool Enable { get; set; }
        public string UserLogin { get; set; }
        public string OperatorUser { get; set; }
        public UserType UserType { get; set; }
        public bool SkipNotifyMail { get; set; }
        public string AddressIp { get; set; }
    }
}
