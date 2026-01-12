using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class PriceListElement
    {
        public string PriceListCode { get; set; }

        public string BrandCode { get; set; }

        public string ProductCode { get; set; }

        public List<DTO.ProductPricing> Details { get; set; }
    }
}