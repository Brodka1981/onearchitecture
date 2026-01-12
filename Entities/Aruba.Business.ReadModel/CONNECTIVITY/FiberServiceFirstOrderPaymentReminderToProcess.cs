using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceFirstOrderPaymentReminderToProcess
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public DateTime CreatedOnUtc { get; set; }
    }
}