using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CatalogAdditionalProduct : CatalogProduct
    {
        //public new List<CatalogAdditionalProduct> Addons { get; set; } // Addons for the addon
        public List<string> IncompatibleProductIDs { get; set; } // IDs of the incompatible products
    }
}
