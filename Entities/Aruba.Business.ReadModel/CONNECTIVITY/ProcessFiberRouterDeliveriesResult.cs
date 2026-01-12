using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberRouterDeliveriesResult
    {
        public int ToProcess { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public int NotApplicable { get; set; }
        public List<FiberRouterDeliveryProcessingResult> Details { get; set; }
    }

    public class FiberRouterDeliveryProcessingResult
    {
        public int ServiceId { get; set; }
        public string WorkOrderCode { get; set; }
        public string Type { get; set; }
        public string Details { get; set; }
    }
}