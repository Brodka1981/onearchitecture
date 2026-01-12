using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class SendReminderDnsConfigurationResult
    {
        public SendReminderDnsConfigurationResult()
        {
            this.SendResult = new List<SendResult>();
        }
        
        public int SendResultCount
        {
            get
            {
                return this.SendResult.Count;
            }
        }
        public List<SendResult> SendResult { get; set; }
    }

    public class SendResult
    {
        public int ServiceID { get; set; }
        public int OrderID { get; set; }
        public string Address { get; set; }
        public string Message { get; set; }
    }
}