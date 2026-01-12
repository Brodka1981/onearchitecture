using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class SendReminderAutoRenewResult
    {
        public SendReminderAutoRenewResult()
        {
            this.Errors = new List<string>();
            this.Warning = new List<string>();
            this.Success = new List<string>();
        }

        public List<string> Errors { get; set; }
        public List<string> Warning { get; set; }
        public List<string> Success { get; set; }

        public int ErrorCount { get; set; }
        public int WarningCount { get; set; }
        public int SuccessCount { get; set; }
        public int AutorenewCount { get; set; }
    }
}