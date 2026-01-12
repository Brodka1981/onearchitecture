using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class PostNotificationTemplate
    {
        public int NotificationID { get; set; }
        public int LanguageID { get; set; }
        public int ChannelID { get; set; }
        public int FormatID { get; set; }
        public string TemplateTitle { get; set; }
        public string TemplateContent { get; set; }
        public List<string> Attachments { get; set; }
        public string Note { get; set; }
        public int? MasterTemplateID { get; set; }
    }
}
