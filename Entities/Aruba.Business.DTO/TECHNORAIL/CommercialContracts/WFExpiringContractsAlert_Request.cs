using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class WFExpiringContractsAlert_Request
    {
        public string uniqueContextCode { get; set; }        
        public int? daysInAdvanceFrom { get; set; } //daysInAdvance
        public int? daysInAdvanceTo { get; set; }
        public bool? sendMailToCustomer { get; set; }
        public bool? isAutoRenew { get; set; }
        public bool? sendMailToSellers { get; set; }
        public bool? sendMailToOperators { get; set; }
        public int? minContractDuration { get; set; }
    }
}
