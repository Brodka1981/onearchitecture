using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class SendExpiringReminderResult
    {
        public SendExpiringReminderResult()
        {
            this.Errors = new List<string>();
        }

        public List<string> Errors { get; set; }
                
        protected int ErrorCount
        {
            get
            {
                return Errors.Count;
            }
        }

        public int SuccessCount { get; set; }
        public int TotalCount { get; set; }
    }
}
