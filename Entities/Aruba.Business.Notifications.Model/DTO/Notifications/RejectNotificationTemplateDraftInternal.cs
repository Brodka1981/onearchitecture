using System;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class RejectNotificationTemplateDraftInternal
    {
        public bool IsScoped { get; set; }
        public int NotificationTemplateDraftId { get; set; }
        public string Note { get; set; }
    }
}
