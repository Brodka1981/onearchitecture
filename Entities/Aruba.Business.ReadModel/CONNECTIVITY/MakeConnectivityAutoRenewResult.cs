using System;

namespace Aruba.Business.ReadModel
{
    public class MakeConnectivityAutoRenewResult
    {
        public int OrderId { get; set; }
        public bool IsAutoPayEnqueued { get; set; }
        public DateTime? AutoPayRetryUntil { get; set; }
        public bool IsEInvoicingProcessed { get; set; }
    }
}
