using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class NotificationTemplateDraft : NotificationTemplate
    {
        public int NotificationTemplateDraftID { get; set; }
        public DateTime? PostponedToUtc { get; set; }
    }
}
