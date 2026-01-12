using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterRenewModuleInfo
    {
        public Enums.MyDatacenterModuleType ModuleType { get; set; }
        public int ModuleID { get; set; }
        public int? DeviceID { get; set; }
        public bool AutoRenew { get; set; }
        public int? FrequencyDuration { get; set; } 
    }
}
