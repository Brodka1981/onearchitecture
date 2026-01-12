using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class NotificationTemplate
        : NotificationTemplateBase
    {
        public string TemplateTitle { get; set; }
        public string TemplateContent { get; set; }
        public List<string> Attachments { get; set; }
        public int? MasterTemplateID { get; set; }
    }
}
