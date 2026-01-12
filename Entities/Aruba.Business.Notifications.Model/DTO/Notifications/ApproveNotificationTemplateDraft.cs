using System;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class ApproveNotificationTemplateDraft
    {
        public int NotificationTemplateDraftId { get; set; }
        public DateTime? PostponedToUtc { get; set; }
        public string Note { get; set; }
    }
}
