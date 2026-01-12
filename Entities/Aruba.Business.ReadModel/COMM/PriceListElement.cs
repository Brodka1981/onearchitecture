using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PriceListElement
    {
        public PriceListElement()
        {
            ProductPricings = new List<ProductPricing>();
        }

        public string ProductCode { get; set; }
        public string ProductName { get; set; }

        public string ProductCategoryCode { get; set; }
        public string ProductCategoryName { get; set; }

        public List<ProductPricing> ProductPricings { get; set; }
    }
}
