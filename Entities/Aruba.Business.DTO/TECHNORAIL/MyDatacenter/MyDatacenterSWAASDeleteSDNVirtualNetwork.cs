using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
   

    public class MyDatacenterSWAASDeleteSDNVirtualNetwork
    {
        public string CallbackUrl { get; set; }
    }

    public class MyDatacenterSWAASDeleteSDNResource
    {
        public string CallbackUrl { get; set; }
        public MyDatacenterSWAASSwitchInfo Options { get; set; }
    }
}
