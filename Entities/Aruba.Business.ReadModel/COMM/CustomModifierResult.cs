using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomModifierResult
    {
        public CustomModifierResult()
        {
            PriceListElements = new Dictionary<string, PriceListElement>();
        }

        public string RootProductCode { get; set; }

        public int Quantity { get; set; }

        /// <summary>
        /// Modified price list elements for products equal to/or children of RootProductCode
        /// </summary>
        public Dictionary<string, PriceListElement> PriceListElements { get; set; }
    }
}
