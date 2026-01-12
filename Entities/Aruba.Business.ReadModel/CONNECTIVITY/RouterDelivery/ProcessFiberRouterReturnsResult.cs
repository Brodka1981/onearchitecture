using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberRouterReturnsResult
    {
        public int NotificationsSent { get; set; }
        public int OrderCreationsEnqueued { get; set; }
        public int OrdersPaid { get; set; }
        public int OrdersUnpaid { get; set; }
        public int Errors { get; set; }
        public List<ProcessFiberRouterReturnsProcessingResult> Details { get; set; }
    }

    public class ProcessFiberRouterReturnsProcessingResult
    {
        public int? RouterReturnId { get; set; }
        public string Details { get; set; }
    }
}