using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class SendNotificationInternal
    {
        public long NotificationEventID { get; set; }
        public int ServiceTypeID { get; set; }
        public List<SendingNotificationDeliveryDataInternal> DeliveryDataInternals { get; set; }
        public int? QueueID { get; set; }
        public int Priority { get; set; }
    }
}
