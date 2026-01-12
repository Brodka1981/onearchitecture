using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class PostNotificationTemplateInternal
    {
        public int NotificationID { get; set; }
        public int LanguageID { get; set; }
        public int ChannelID { get; set; }
        public int FormatID { get; set; }
        public string TemplateTitle { get; set; }
        public string TemplateContent { get; set; }
        public List<string> Attachments { get; set; }
        public bool IsScoped { get; set; }
        public string Note { get; set; }
        public int? MasterTemplateID { get; set; }
    }
}
