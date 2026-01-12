using Aruba.Business.Notifications.Model.Enums;
using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class PostNotificationInternal
    {
        public int ServiceTypeID { get; set; }
        public int NotificationTypeID { get; set; }
        public string Description { get; set; }
        public int Priority { get; set; }
        public int QueueID { get; set; }
        public int MaxRetries { get; set; }
        public int CategoryID { get; set; }
        public CertificationTypes CertificationType { get; set; }
        public List<NotificationSender> Senders { get; set; }
        public List<Parameter> Parameters { get; set; }
        public bool IsScoped { get; set; }
    }
}
