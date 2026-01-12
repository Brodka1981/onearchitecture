using Aruba.Business.Notifications.Model.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class NotificationInfo
    {
        public int NotificationID { get; set; }
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public string Description { get; set; }
        public int Priority { get; set; }
        public int QueueID { get; set; }
        public int MaxRetries { get; set; }
        public int CertificationTypeID { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public Category Category { get; set; }
        public List<ActiveRelease> ActiveReleases { get; set; }
    }
}
