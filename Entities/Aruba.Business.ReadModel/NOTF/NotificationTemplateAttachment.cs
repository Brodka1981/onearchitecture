using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class NotificationTemplateAttachment
    {
        public int NotificationTemplateAttachmentsID { get; set; }
        public int NotificationID { get; set; }
        public int LanguageID { get; set; }
        public int ChannelID { get; set; }
        public string AttachmentFileName { get; set; }

    }
}
