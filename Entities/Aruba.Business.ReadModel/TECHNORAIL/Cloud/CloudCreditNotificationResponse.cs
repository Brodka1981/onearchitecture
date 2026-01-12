using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CloudCreditNotificationResponse
    {
        public bool AutoRechargeScheduled { get; set; }
        public decimal? AutoRechargeAmount { get; set; }
        public List<string> Recipients { get; set; }
        public string Message { get; set; }        

        public CloudCreditNotificationResponse()
        {
            this.Recipients = new List<string>();
        }        
    }
}
