using System;
using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceWorkOrderResult
    {
        public int? CurrentPage { get; set; }
        public int TotalRecord { get; set; }
        public List<FiberServiceWorkOrder> WorkOrders { get; set; }
    }

    public class FiberServiceWorkOrder
    {
        public int WorkOrderId { get; set; }
        public FiberServiceWorkOrderType Type { get; set; }
        public int? ServiceId { get; set; }
        public string OrderCodeOLO { get; set; }
        public string OrderCodeWHS { get; set; }
        public int? OrderId { get; set; }
        public DateTime StartDateUtc { get; set; }
        public DateTime UpdateDateUtc { get; set; }
        public DateTime? EndDateUtc { get; set; }
        public DateTime? CompletionDateUtc { get; set; }
        public bool? IsRadiusProcessed { get; set; }
        public bool? IsAcsProcessed { get; set; }
        public bool IsClosed { get; set; }
        public bool IsFinalized { get; set; }
        public bool? IsServiceOrderProcessingCompleted { get; set; }
        public FiberServiceWorkOrderStatus Status { get; set; }
        public string OFServiceId { get; set; }
    }
}