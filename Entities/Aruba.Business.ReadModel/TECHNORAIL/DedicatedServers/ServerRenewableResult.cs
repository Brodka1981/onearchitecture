using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.DedicatedServers
{
    public class ServerRenewableResult
    {
        public int? ServerID { get; set; }
        public int? CustomerID { get; set; }
        public bool IsInGroup { get; set; }
        public bool IsActive { get; set; }
        public bool HasUnpaidOrders { get; set; }
    }
}