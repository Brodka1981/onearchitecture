using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServicesCostSummary
    {
        public int ServiceId { get; set; }
        public FiberServiceOrderCustomerType FiberServiceOrderCustomerType { get; set; }
        public string OrderCodeOLO { get; set; }
        public string OFResourceId { get; set; }
        public string FWe2eId { get; set; }
        public bool IsCgnat { get; set; }
    }
}