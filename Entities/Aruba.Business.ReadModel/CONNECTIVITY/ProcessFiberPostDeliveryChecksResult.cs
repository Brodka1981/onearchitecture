using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberPostDeliveryChecksResult
    {
        public List<FiberPostDeliveryCheckProcessingResult> Results { get; set; }
    }

    public class FiberPostDeliveryCheckProcessingResult
    {
        public int ServiceId { get; set; }
        public string OFResourceId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
    }
}