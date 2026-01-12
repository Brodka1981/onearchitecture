using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ProcessFiberActivationInProgressRemindersParameter
    {
        public List<ProcessFiberActivationInProgressRemindersReminderConfiguration> Reminders { get; set; }
    }

    public class ProcessFiberActivationInProgressRemindersReminderConfiguration
    {
        public string ReminderCode { get; set; }
        public int MinDaysAfterRequestSending { get; set; }
        public int? MaxDaysAfterRequestSending { get; set; }
    }
}