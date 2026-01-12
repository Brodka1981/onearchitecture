using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceSddPaymentFailNotificationToProcess
    {
        public long SddPaymentId { get; set; }
        public int OrderId { get; set; }
        public int ServiceId { get; set; }
    }
}