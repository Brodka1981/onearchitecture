using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class ConnectivityOrderResult
    {
        public ConnectivityType ConnectivityType { get; set; }
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public int EInvoicingOrderQueueItemId { get; set; }
    }
}