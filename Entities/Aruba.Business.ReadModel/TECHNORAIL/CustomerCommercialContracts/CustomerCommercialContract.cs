using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerCommercialContract : CustomerCommercialContractInfoBase
    {
        public int? ContractDurationMonth { get; set; }
        public bool IsAutoRenew { get; set; }
        public int? RenewDurationMonth { get; set; }
        public string PaymentTerm { get; set; }
        public int? BillingFrequency { get; set; }
        public DateTime? NextRenewServiceDate { get; set; }
        public List<CustomerCommercialContractService> ContractServices { get; set; }
        public decimal? ServicePrice { get; set; }
        public decimal? MonthlyServicePrice { get; set; }
        public string CurrencyCode { get; set; }
        public bool HasUnpaidOrders { get; set; }
        public bool IsAnticipated { get; set; }
        public bool WasAutoRenew { get; set; }
        public bool IsEvaded { get; set; }

        public bool IsRenewable { get; set; }
        public string OneTimePaymentTerm { get; set; }
        public bool HasPendingMigration { get; set; }
        public bool RenewalFromCustomerArea { get; set; }
    }

}
