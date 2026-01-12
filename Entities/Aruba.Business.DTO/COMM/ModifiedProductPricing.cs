using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ModifiedProductPricing : ProductPricing
    {
        public int PriceListElementID { get; set; }
    }
}
