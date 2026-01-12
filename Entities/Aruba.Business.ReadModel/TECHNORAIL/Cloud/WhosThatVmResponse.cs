using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudInfoResponse
    {
        public string CountryCode { get; set; }
        public string VirtualMachineStatus { get; set; }
        public string CloudUserStatus { get; set; }
        public bool isReseller { get; set; }
    }
}
