using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.DTO
{
    public sealed class SaveNotificationTemplateItemInternal : PostNotificationTemplateInternal
    {
        public bool ToDelete { get; set; }
    }
}
