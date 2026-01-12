using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class WFSmsSendInternalPaymentNotification_Response
    {
        public List<WFSmsSendInternalPaymentNotification_Response_ProfilesProcessed> ProfileProcessed { get; set; }

        public WFSmsSendInternalPaymentNotification_Response()
        {
            ProfileProcessed = new List<WFSmsSendInternalPaymentNotification_Response_ProfilesProcessed>();
        }

        public class WFSmsSendInternalPaymentNotification_Response_ProfilesProcessed
        {
            //public string UsernameMobyt { get; set; }
            public int InternalPaymentNotificationID { get; set; }
            public int PaymentID { get; set; }
            public int OrderID { get; set; }
            public string Error { get; set; }
            public bool Success { get; set; }
        }

    }
}
