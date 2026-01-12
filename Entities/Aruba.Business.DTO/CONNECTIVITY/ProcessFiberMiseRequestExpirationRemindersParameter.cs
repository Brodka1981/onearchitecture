using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ProcessFiberMiseRequestExpirationRemindersParameter
    {
        public List<ProcessFiberMiseRequestExpirationRemindersReminderConfiguration> Reminders { get; set; }
    }

    public class ProcessFiberMiseRequestExpirationRemindersReminderConfiguration
    {
        public string ReminderCode { get; set; }
        public int MinDaysFromVoucherRequest { get; set; }
        public int MaxDaysFromVoucherRequest { get; set; }
    }
}