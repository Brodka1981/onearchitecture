using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PleskLicensesNotificationTemplateInfoResult
    {
        public int NotificationID { get; set; }
        public int LanguageID { get; set; }
        public int ChannelID { get; set; }
        public string TemplateTitle { get; set; }
        public string TemplateContent { get; set; }
        public Enums.MailFormat MailFormat { get; set; }
        public List<NotificationTemplateAttachment> NotificationTemplateAttachments { get; set; }
        public int? MasterTemplateID { get; set; }
        public bool WrongParameters { get; set; }
        public bool WrongResources { get; set; }
        public bool WrongSnippets { get; set; }
    }
}
