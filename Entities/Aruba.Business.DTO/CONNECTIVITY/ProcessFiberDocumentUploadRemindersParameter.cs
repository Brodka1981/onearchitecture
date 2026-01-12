using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ProcessFiberDocumentUploadRemindersParameter
    {
        public List<ProcessFiberDocumentUploadRemindersReminderConfiguration> Reminders { get; set; }
    }

    public class ProcessFiberDocumentUploadRemindersReminderConfiguration
    {
        public string ReminderCode { get; set; }
        public int MinDaysAfterPayment { get; set; }
        public int? MaxDaysAfterPayment { get; set; }
    }
}