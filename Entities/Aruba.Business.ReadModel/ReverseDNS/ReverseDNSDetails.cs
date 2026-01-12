using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ReverseDNSDetails
    {
        public string IPAddress { get; set; }
        public string[] HostNames { get; set; }
        public bool HasToBeUpdate { get; set; }
    }
}