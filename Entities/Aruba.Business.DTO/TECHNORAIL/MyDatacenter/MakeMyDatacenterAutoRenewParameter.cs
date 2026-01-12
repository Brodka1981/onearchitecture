using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;

namespace Aruba.Business.DTO
{
    public class MakeMyDatacenterAutoRenewParameter
    {
        public DTO.Enums.MyDatacenterAutoRenewModuleType ModuleType { get; set; }
        public int ServiceId { get; set; }
        public bool? SendOrderMail { get; set; }
        public int DurationRenew { get; set; }
        public int? OrderIdRenew { get; set; }
        public DateTime NextRenewDate { get; set; }
        public string CloudDcsUsername { get; set; }
    }
}
