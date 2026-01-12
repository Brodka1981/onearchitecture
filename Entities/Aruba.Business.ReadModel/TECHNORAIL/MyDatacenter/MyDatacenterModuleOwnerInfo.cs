using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterModuleOwnerInfo
    {
        public int IdLogin { get; set; }
        public string Login { get; set; }
        public int IdAnagrafica { get; set; }
        public string ModuleName { get; set; }
        public int ModuleID { get; set; }
        public int ModuleType { get; set; }
        public bool IsActive { get; set; }
        public int AutoRenewFrequency { get; set; }
        public bool AutoRenew { get; set; }
        public string CloudDcsUsername { get; set; }
    }
}
