using System;

namespace Aruba.Business.ReadModel
{
    public class Office365GetUnpaidOrdersReminderResult
    {
        public Office365GetUnpaidOrdersReminderResult()
        { }

        public int OrderID { get; set; }
        public int ServiceID { get; set; }
        public DateTime OrderDate { get; set; }
    }
}
