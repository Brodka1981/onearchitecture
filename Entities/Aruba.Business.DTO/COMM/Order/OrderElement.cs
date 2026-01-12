using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class OrderElement
    {
        public int ElementNumber { get; set; }
        public int? ParentElementNumber { get; set; }
        public string ProductCode { get; set; }
        public int Quantity { get; set; }
        public int Periods { get; set; }
        public List<OrderElementProvisioningParameter> ProvisioningParameters { get; set; }
        public string ProductVariantCode { get; set; }
    }
}
