using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MakeCloudAutoRechargeParameter
    {
        public int CloudComputingId { get; set; }
        public int? OrderId { get; set; }
        public bool? SendMail { get; set; }
    }
}
