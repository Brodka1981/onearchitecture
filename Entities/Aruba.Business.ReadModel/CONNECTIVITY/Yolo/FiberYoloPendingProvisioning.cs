using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberYoloPendingProvisioning
    {
        public int WorkOrderId { get; set; }
        public string WorkOrderCode { get; set; }
        public int AdditionalServiceId { get; set; }
        public FiberServiceAdditionalServiceType AdditionalServiceType { get; set; }
        public FiberServiceWorkOrderType WorkOrderType { get; set; }
        public DateTime ActionDate { get; set; }
        public string ServiceNumber { get; set; }
        public string ServiceNumber2 { get; set; }
    }
}