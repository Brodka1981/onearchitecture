using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ServerGroupInfo : ServerBaseInfo
    {
        public int ServersCount { get; set; }
        public List<ReadModel.OrderInfo> AssociatedOrder { get; set; }
        public bool Renewable { get; set; }
    }
}