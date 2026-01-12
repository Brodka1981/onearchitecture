using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.DELIVERY.ServiceExpiryNotification
{
    public class SendExpiryServiceNotificationResult
    {
        public SendExpiryServiceNotificationResult()
        {
            NotificationsSent = new List<NotificationSent>();
            HasErrors = false;
        }

        public List<NotificationSent> NotificationsSent { get; set; }
        public bool HasErrors { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class NotificationSent
    {
        public string Address { get; set; }
        public string ServicesIds { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
    }
}
