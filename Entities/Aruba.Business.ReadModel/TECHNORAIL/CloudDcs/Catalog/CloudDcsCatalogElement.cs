using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsCatalogElement
    {
        public bool IsSoldOut { get; set; }
        public string ProductCode { get; set; }
        public string DisplayName { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountedPrice { get; set; }
        public decimal SetupFeePrice { get; set; }

        public List<CloudDcsBaseConfigProduct> BaseConfigProducts { get; set; }
        public List<CloudDcsProductFeature> Features { get; set; }


    }
}
