using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class PayMyDatacenterAutoRenewParameter
    {
        public Enums.MyDatacenterAutoRenewModuleType ModuleType { get; set; }
        public int ModuleId { get; set; }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int LoginId { get; set; }
        public DateTime NextRenewDate { get; set; }
        public string CloudDcsUsername { get; set; }
    }
}
