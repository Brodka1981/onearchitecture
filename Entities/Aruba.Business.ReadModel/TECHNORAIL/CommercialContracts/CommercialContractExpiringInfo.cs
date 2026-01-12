using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractExpiringInfo
    {
        public string ContractCode { get; set; }
        public DateTime ExpiringDate { get; set; }
        public bool IsAutoRenew { get; set; }
        public int CustomerID { get; set; }
        public int LoginID { get; set; }
        public bool SendMailToCustomer { get; set; }
        public int? ContractDurationMonth { get; set; }
        public DateTime? ContractDate { get; set; }
        public int? RenewDurationMonth { get; set; }
        public bool HasPendingMigration { get; set; }
        public int IDStatoPreparazione { get; set; }
    }
}
