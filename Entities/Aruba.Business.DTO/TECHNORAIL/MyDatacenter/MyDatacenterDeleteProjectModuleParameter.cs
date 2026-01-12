using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterDeleteProjectModuleParameter
    {
        public int? ProjectID { get; set; } //MyDatacenterID
        public int? ModuleID { get; set; }
        public Enums.MyDatacenterModuleType? ModuleType { get; set; }
    }
}
