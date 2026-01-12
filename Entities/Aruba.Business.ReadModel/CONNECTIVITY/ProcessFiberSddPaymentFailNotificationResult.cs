using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberSddPaymentFailNotificationResult
    {
        public int Found { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public int AlreadyProcessed { get; set; }
        public List<ProcessFiberSddPaymentFailNotificationResultDetail> Details { get; set; }
    }

    public class ProcessFiberSddPaymentFailNotificationResultDetail
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public bool IsProcessed { get; set; }
        public string CustomerProcessingError { get; set; }
        public string OperatorProcessingError { get; set; }
    }
}