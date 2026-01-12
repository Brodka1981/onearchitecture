using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceVoiceInvoiceCallHistoryResult
    {
        public int Picked { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public List<FiberServiceVoiceInvoiceCallHistoryResultDetail> Details { get; set; }
    }

    public class FiberServiceVoiceInvoiceCallHistoryResultDetail
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
    }
}