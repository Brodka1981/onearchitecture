using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudOrderDetails : ArubaOrder
    {
        public List<CloudOrderItemWithRechargeDetail> Items { get; set; }
    }
}
