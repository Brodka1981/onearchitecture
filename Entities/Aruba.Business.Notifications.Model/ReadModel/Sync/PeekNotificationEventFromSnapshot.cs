using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class PeekNotificationEventFromSnapshot : NotificationEventWithParameters
    {
        public bool ToDelete { get; set; }
        public int DeliveryDataCount { get; set; }
    }
}
