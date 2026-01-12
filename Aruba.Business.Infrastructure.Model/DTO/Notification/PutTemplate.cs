using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Infrastructure.Model.DTO.Notification
{
    public class PutTemplate
    {
        public int NotificationId { get; set; }
        public int LanguageId { get; set; }
        public int ChannelId { get; set; }
        public string TemplateTitle { get; set; }
        public string TemplateContent { get; set; }
    }
}
