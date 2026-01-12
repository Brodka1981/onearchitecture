using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class AutoRenewRepricingReminderSetup
    {
        public int DayReminder { get; set; }
        public string TemplateMail { get; set; }
        public string Language { get; set; }
        public DateTime RepriceDate { get; set; }
        public List<int> ServiceStatues { get; set; }
    }
}
