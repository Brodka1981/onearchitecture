using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class SmsAutomaticRenewalInternal : SmsAutomaticRenewal
    {
        public int? Company { get; set; }
        public ProductFamily ProductFamily { get; set; }
        public ServiceType ServiceType { get; set; }
        public int Quantity { get; set; }
        public string UserLogin { get; set; }
        public string OperatorUser { get; set; }
        public UserType UserType { get; set; }
        public string AddressIp { get; set; }
        public bool SkipNotification { get; set; }
        public bool ForceDisableAutoRecharge { get; set; }

        public SmsAutomaticRenewalInternal()
        {
            Quantity = 0;
        }

        public SmsAutomaticRenewalInternal(SmsAutomaticRenewal smsAutomaticRenewal)
            : base()
        {
            this.AutoRenewLimit = smsAutomaticRenewal.AutoRenewLimit;
            this.DeviceId = smsAutomaticRenewal.DeviceId;
            this.DeviceType = smsAutomaticRenewal.DeviceType;
            this.Enable = smsAutomaticRenewal.Enable;
            this.IDVarianteArticolo = smsAutomaticRenewal.IDVarianteArticolo;
            this.ServiceId = smsAutomaticRenewal.ServiceId;
        }
    }
}
