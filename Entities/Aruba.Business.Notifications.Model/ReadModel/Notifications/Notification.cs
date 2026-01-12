using System;
using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class Notification
    {
        public int NotificationID { get; set; }
        public int ServiceTypeID { get; set; }
        public string ServiceTypeCode { get; set; }
        public int NotificationTypeID { get; set; }
        public string NotificationTypeCode { get; set; }
        public string Description { get; set; }
        public int Priority { get; set; }
        public int QueueID { get; set; }
        public string QueueDescription { get; set; }
        public int MaxRetries { get; set; }
        public List<NotificationSender> Senders { get; set; }
        public bool Allowed { get; set; }
        public int CertificationTypeID { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public Category Category { get; set; }
        public List<Parameter> Parameters { get; set; }
        public List<NotificationTemplateBase> NotificationTemplates { get; set; }
        public List<ActiveRelease> ActiveReleases { get; set; }
    }
}
