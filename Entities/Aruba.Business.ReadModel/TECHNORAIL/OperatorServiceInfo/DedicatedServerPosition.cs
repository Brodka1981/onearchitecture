using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo
{
    public class DedicatedServerPosition
    {
        public string ServerFarmName { get; set; }
        public string Room { get; set; }
        public string Island { get; set; }
        public string Row { get; set; }
        public int? Rack { get; set; }
        public List<string> AdminList { get; set; }

    }
}
