using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class UpdateFlexibleContract
    {
        public int FlexibleContractID { get; set; }
        public decimal? MonthlyCommitment { get; set; }
        public string Note { get; set; }
        public string ContractCode { get; set; }
        public string OfferCode { get; set; }
        public int? InvoiceFrequency { get; set; }
        public int? PaymentTypeID { get; set; }
        public bool CommitmentAdjustmentOrderEnabled { get; set; }
        public bool HideContractInCustomerArea { get; set; }
    }
}
