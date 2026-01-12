using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerFlexCommercialContractDetail
    {
        public int ContractId { get; set; }
        public Enums.FlexCommercialContractStatus ContractStatusId { get; set; }
        public DateTime? ContractDate { get; set; }
        public string ContractCode { get; set; }
        public DateTime? ContractExpirationDate { get; set; }
        public int? ContractDurationMonth { get; set; }
        public int? PaymentTypeID { get; set; }
        public int? BillingFrequency { get; set; }
        public decimal? TotalAmount { get; set; }
        public string Language { get; set; }
        public bool IsPriceListHidden { get; set; }
        public CustomerFlexCommercialContractProductSheet PriceList { get; set; }
        public CustomerFlexCommercialContractProductSheet ManagedServicesPriceList { get; set; }
    }

}
