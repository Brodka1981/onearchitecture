using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterModuleOrderIdentifier : MyDatacenterModuleIdentifier
    {
        public bool IsRenewal { get; set; }

        public MyDatacenterModuleOrderIdentifier() :base() 
        {
            IsRenewal = false;
        }

        public MyDatacenterModuleOrderIdentifier(int moduleId, Enums.MyDatacenterModuleType moduleType, bool isRenewal) : base(moduleId,moduleType)
        {
            IsRenewal = IsRenewal;
        }
    }
}
