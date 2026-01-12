using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class SendMailForConnectivityAutomaticRenewalRequest
    {
        public int ServiceId { get; set; }        
        public string NotificationType { get; set; }
        public Enums.DeviceType DeviceType { get; set; }
        public bool IsNewMandate { get; set; }
        public int? MandateId { get; set; }
    }
}