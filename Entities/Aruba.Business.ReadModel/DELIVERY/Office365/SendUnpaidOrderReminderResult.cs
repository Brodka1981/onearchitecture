using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class SendUnpaidOrderReminderResult
    {
        public SendUnpaidOrderReminderResult()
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
