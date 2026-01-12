using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberEInvoicingOrderQueueResult
    {
        public int ToProcess { get; set; }
        public int Completed { get; set; }
        public int Pending { get; set; }
        public int Failed { get; set; }
        public List<ProcessFiberEInvoicingOrderQueueProcessingResult> Details { get; set; }
    }

    public class ProcessFiberEInvoicingOrderQueueProcessingResult
    {
        public int OrderId { get; set; }
        public int? QueueItemId { get; set; }
        public string Result { get; set; }
        public List<string> Details { get; set; }
    }
}
