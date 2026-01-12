using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ProcessFiberFirstOrderPaymentRemindersParameter
    {
        public List<ProcessFiberFirstOrderPaymentRemindersReminderConfiguration> Reminders { get; set; }
    }

    public class ProcessFiberFirstOrderPaymentRemindersReminderConfiguration
    {
        public string ReminderCode { get; set; }
        public int MinDaysAfterCreation { get; set; }
        public int? MaxDaysAfterCreation { get; set; }
    }
}