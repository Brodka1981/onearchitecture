using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterModuleLight
    {
        public int ModuleId { get; set; }
        public Enums.MyDatacenterModuleType ModuleType { get; set; }
        public string ModuleName { get; set; }
        public string ModuleCustomName { get; set; }
        public DateTime? ActivationDate { get; set; } = null;
        public DateTime? ExpirationDate { get; set; } = null;

    }
}
