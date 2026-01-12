using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DeactivateCloudServiceOrderDetails
    {
        public int OrderID { get; set; }
        public bool Discarded { get; set; }
        public int ItemsID { get; set; }
    }

    public class DeactivateCloudServiceDetails
    { 
        public int CloudComputingID { get; set; }
        public List<DeactivateCloudServiceOrderDetails> OrdersDiscarded { get; set; }

        public DeactivateCloudServiceDetails()
        {
            OrdersDiscarded = new List<DeactivateCloudServiceOrderDetails>();
        }
    }
}
