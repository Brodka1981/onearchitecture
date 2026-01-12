using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class ReleaseNotification
    {
        public int ReleaseNotificationId { get; set; }
        public int ReleaseId { get; set; }
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
    }
}
