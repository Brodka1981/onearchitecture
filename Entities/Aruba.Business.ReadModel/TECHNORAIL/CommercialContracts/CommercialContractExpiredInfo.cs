using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractExpiredInfo
    {
        public string ContractCode { get; set; }
        public DateTime ExpiringDate { get; set; }
        public bool IsAutoRenew { get; set; }
        public int CustomerID { get; set; }
        public int LoginID { get; set; }
       // public bool SendMailToCustomer { get; set; }
    }
}
