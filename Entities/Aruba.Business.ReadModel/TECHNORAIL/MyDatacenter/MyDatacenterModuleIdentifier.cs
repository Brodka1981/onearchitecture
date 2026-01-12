using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterModuleIdentifier
    {
        public int ModuleId { get; set; }
        public Enums.MyDatacenterModuleType ModuleType { get; set; }
        public MyDatacenterModuleIdentifier() { }

        public MyDatacenterModuleIdentifier(int moduleId, Enums.MyDatacenterModuleType moduleType)
        {
            ModuleId = moduleId;
            ModuleType = moduleType;
        }
    }
}
