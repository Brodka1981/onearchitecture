using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceReminder
    {
        public string ReminderCode { get; set; }
        public string ReminderContext { get; set; }
        public DateTime? ProcessedOnUtc { get; set; }
    }
}