using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProductVariant
    {
        private List<ProductFeature> productFeatures = new List<ProductFeature>();

        public string ProductVariantCode { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public int ProductCategoryID { get; set; }
        public List<ProductFeature> ProductFeatures
        {
            get { return productFeatures; }
        }
    }
}