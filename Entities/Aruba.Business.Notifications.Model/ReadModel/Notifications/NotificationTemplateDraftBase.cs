using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class NotificationTemplateDraftBase : NotificationTemplateBase
    {
        public int NotificationTemplateDraftID { get; set; }
        public DateTime? PostponedToUtc { get; set; }
    }
}
