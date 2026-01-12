using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class VpsInfo : VpsServerBaseInfo
    {
        public VpsInfo()
        {
            AssociatedOrders = new List<OrderInfo>();
        }

        public bool IsProfessional { get; set; }
        public List<ReadModel.OrderInfo> AssociatedOrders { get; set; }
        public string OrderCode { get; set; }
        public string OrderDescription { get; set; }
    }
}
