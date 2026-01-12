using System;
using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.ReadModel.Notification
{
    public class NotificationTemplate
    {
        public int NotificationID { get; set; }
        public int LanguageID { get; set; }
        public int ChannelID { get; set; }
        public string TemplateContent { get; set; }
        public string TemplateTitle { get; set; }
        public string MailFormat { get; set; }
        public DateTime? CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public List<NotificationParameter> Parameters { get; set; }
    }
}
