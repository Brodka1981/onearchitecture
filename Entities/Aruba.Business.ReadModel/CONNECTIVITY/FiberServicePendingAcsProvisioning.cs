using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServicePendingAcsProvisioning
    {
        public int ServiceId { get; set; }
        public int WorkOrderId { get; set; }
        public string WorkOrderCodeOLO { get; set; }
        public int? OrderId { get; set; }
        public string OFResourceId { get; set; }
        public string OFServiceId { get; set; }
        public FiberServiceWorkOrderStatus WorkOrderStatus { get; set; }
    }
}