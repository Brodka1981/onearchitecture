using Aruba.Business.Notifications.Model.Enums;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class SendingNotificationDeliveryDataInternal
    {
        public long DeliveryDataID { get; set; }
        public int ChannelID { get; set; }
        public CertificationTypes CertificationType { get; set; }
    }
}
