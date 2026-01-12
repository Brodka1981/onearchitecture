using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SetMyDatacenterAutoRenewParameter
    {
        public List<MyDatacenterAutoRenewModule> Modules { get; set; } 
        public bool? EnableAutoRenew { get; set; }
        public int? DeviceId { get; set; }
        public DeviceType? DeviceType { get; set; }
        public string MultiOrderID { get; set; }

        public MyDatacenterDisableAutoRenewProjectAction? DisableAction { get; set; }

        public SetMyDatacenterAutoRenewParameter()
        {
            Modules = new List<MyDatacenterAutoRenewModule>();
        }
    }

    public class MyDatacenterAutoRenewModule
    {
        public MyDatacenterAutoRenewModuleType ModuleType { get; set; }
        public int ModuleID { get; set; }
        public int? FrequencyDuration { get; set; }

    }
}
