namespace Aruba.Business.ReadModel
{
    public class FiberServicePendingProvisioningFinalization
    {
        public int ServiceId { get; set; }
        public int WorkOrderId { get; set; }
        public string WorkOrderCodeOLO { get; set; }
        public int? OrderId { get; set; }
        public string OFResourceId { get; set; }
        public bool? IsMiseProcessFinalized { get; set; }
    }
}