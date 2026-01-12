using Aruba.Business.Notifications.Model.Enums;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class DeliveryDataToBeQueued
    {
        public long DeliveryDataID { get; set; }
        public long NotificationEventID { get; set; }
        public int Priority { get; set; }
        public int? QueueID { get; set; }
        public int ChannelID { get; set; }
        public int ServiceTypeID { get; set; }
        public CertificationTypes CertificationType { get; set; }
    }
}
