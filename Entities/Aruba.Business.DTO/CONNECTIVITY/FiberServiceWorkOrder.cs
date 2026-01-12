using System;
using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberServiceWorkOrder
    {
        public string OrderCodeOLO { get; set; }
        public FiberServiceWorkOrderType Type { get; set; }
        public int? FiberServiceId { get; set; }
        public int? OrderId { get; set; }
        public DateTime StartDateUtc { get; set; }
        public DateTime? UpdateDateUtc { get; set; }
        public DateTime? EndDateUtc { get; set; }
        public DateTime? CompletionDateUtc { get; set; }
        public FiberServiceWorkOrderStatus Status { get; set; }
    }
}