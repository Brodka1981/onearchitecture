using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerInfo : ServerBaseInfo
    {
        public DedicatedServerInfo()
        {
            AssociatedOrders = new List<OrderInfo>();
        }

        public List<ServerDetailsInfoElement> Attributes { get; set; }

        public string ProductCode { get; set; }
        public string ProductDescription { get; set; }
        public List<OrderInfo> AssociatedOrders { get; set; }
        public bool IsManaged { get; set; }
        public bool IsWebMatrix { get; set; }
        public bool Renewable { get; set; }
        public Dictionary<string, string> OfferDetails { get; set; }
        public Dictionary<string, string> UpgradeDetails { get; set; }
    }
}