using System.Collections.Generic;
using Aruba.Business.ReadModel;

namespace Aruba.Business.DTO.ESecurity
{
    public class PaymentReminderSetUp
    {
        public string ProductCategoryCode { get; set; }
        public OrderType ReminderType { get; set; }
        public List<int> SendIntervals { get; set; }
        public List<ESecurityPaymentReminder> PaymentReminders { get; set; }
    }
}
