using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ModifiedPriceListElement : PriceListElement
    {
        public new List<DTO.ModifiedProductPricing> Details { get; set; }
    }
}
