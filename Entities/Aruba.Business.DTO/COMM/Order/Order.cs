using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class Order
    {
        public string CustomerCode { get; set; }
        public string CompanyCode { get; set; }
        public string BrandCode { get; set; }
        public List<OrderElement> OrderElements { get; set; }
        public string VoucherCode { get; set; }
        public List<LegalContractSignature> ContractSignatures { get; set; }
        public string ConventionCode { get; set; }
        public SelectedPaymentType SelectedPayment { get; set; }
    }
}
