using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SetModuleLinkedServersParameter
    {
        public int ModuleServerId { get; set; }
        public MyDatacenterModuleType ModuleType { get; set; }
        public int ModuleId { get; set; }        
        public bool Active { get; set; }
    }
}
