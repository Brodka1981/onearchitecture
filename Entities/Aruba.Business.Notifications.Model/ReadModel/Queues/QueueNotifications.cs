using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class QueueNotifications
    {

        public int NotificationID { get; set; }
        public string NotificationTypeCode { get; set; }

        public int ServiceTypeID { get; set; }
        public string ServiceTypeCode { get; set; }
    }
}
