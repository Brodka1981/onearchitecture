using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class WFExpiredContractsAlert_Request
    {
        public string uniqueContextCode { get; set; }
        public int? ExpiredFromDays { get; set; }
        public int? ExpiredToDays { get; set; }
        public bool? sendMailToCustomer { get; set; }
        public bool? sendMailToSellers { get; set; }
        public bool? sendMailToOperators { get; set; }
    }
}
