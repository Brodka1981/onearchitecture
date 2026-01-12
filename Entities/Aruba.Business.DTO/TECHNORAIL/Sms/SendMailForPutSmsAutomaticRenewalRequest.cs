namespace Aruba.Business.DTO
{
    public class SendMailForPutSmsAutomaticRenewalRequest
    {
        public string UserLogin { get; set; }
        public int ServiceId { get; set; }
        public string AddressIp { get; set; }
        public bool SendActivationNotification { get; set; }
        public bool SendDeactivationNotification { get; set; }
    }
}