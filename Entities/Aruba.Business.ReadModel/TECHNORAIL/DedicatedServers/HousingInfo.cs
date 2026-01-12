using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class HousingInfo : ServerBaseInfo
    {
        public HousingInfo()
        {
            AssociatedOrders = new List<OrderInfo>();
        }

        public string BandwidthCode { get; set; }
        public string BandwidthDescription { get; set; }
        public string PowerCode { get; set; }
        public string PowerDescription { get; set; }
        public bool Renewable { get; set; }
        public List<OrderInfo> AssociatedOrders { get; set; }
    }
}