using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class  OrderElementInternal
    {
        public int ElementNumber { get; set; }
	    public int? ParentElementNumber { get; set; }
	    public int? ContractID { get; set; }
	    public int? ContractElementID { get; set; }
        public string ProductCode { get; set; }
        public string ProductCodeCI { get { return ProductCode.ToUpperInvariantSmart(); } }
	    //public int PriceListElementID { get; set; }
	    public int Quantity { get; set; }
	    public int Periods { get; set; }
        //public decimal TotalPriceBeforeVat { get; set; }
        //public decimal TotalPriceWithVat { get; set; }
        //public int VatRateID { get; set; }
        public List<OrderElementProvisioningParameter> ProvisioningParameters { get; set; }
        public string ProductVariantCode { get; set; }
        public string ProductVariantCodeCI { get { return ProductVariantCode.ToUpperInvariantSmart(); } }
        public List<OrderElementPrice> Prices { get; set; }
    }
}
