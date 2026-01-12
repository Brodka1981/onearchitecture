using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceEInvoicingOrderQueueItemToProcess
    {
        public int QueueItemId { get; set; }
        public int OrderId { get; set; }
        public int FiberServiceId { get; set; }
        public string InvoicePec { get; set; }
        public string SdiCode { get; set; }
        public int? InvoiceCustomerType { get; set; }
        public DateTime? UpdatedOnUtc { get; set; }
        public int? ProcessingId { get; set; }
    }
}