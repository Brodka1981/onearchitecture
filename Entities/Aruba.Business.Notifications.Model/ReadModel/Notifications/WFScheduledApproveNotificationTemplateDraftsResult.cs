using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class WFScheduledApproveNotificationTemplateDraftsResult
    {
        public bool Success { get; set; }
        public List<NotificationTemplateDraft> ApprovedDrafts { get; set; }
        public List<RejectedDraftInfo> RejectedDrafts { get; set; }
    }
}
