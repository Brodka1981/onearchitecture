using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class PutNotificationQueue
    {
        public int NotificationID { get; set; }
        public int QueueID { get; set; }
    }
}
