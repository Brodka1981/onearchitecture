using System.Collections.Generic;
using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Business.Notifications.Model.Enums;
using Aruba.Business.Notifications.Model.Common;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class OPSendNotificationBase
    {
        public int? Retries { get; set; }
        public int? MaxRetries { get; set; }
        public string TemplatedTitle { get; set; }
        public string TemplatedContent { get; set; }
        public int MessageFormatId { get; set; }
        public string Sender { get; set; }
        public string Recipient { get; set; }
        public List<NotificationParameter> Parameters { get; set; }
        public string Attachments { get; set; }        
        public int? ChannelID { get; set; }
        public CertificationTypes CertificationType { get; set; }        
        public string LanguageIsoCode { get; set; }
        public string BaseTemplatedContent { get; set; }
        public int ServiceTypeID { get; set; }
        public string ReplyTo { get; set; }
    }
}
