using System.Collections.Generic;
using Aruba.Business.ReadModel;

namespace Aruba.Common.Extensions.DTO
{
    public class Product
    {
        public Product()
        {
            ProductFeatures = new List<ProductFeature>();
            Children = new List<Product>();
            ProductParentCategoryCodes = new List<string>();
        }

        public string ProductCode { get; set; }
        public string ProductCodeCI { get { return ProductCode.ToUpperInvariantSmart(); } }
        public string ProductCategoryCode { get; set; }
        public string ParentCategoryCode { get; set; }
        public string RootCategoryCode { get; set; }
        public string ProductCategoryCodeCI { get { return ProductCategoryCode.ToUpperInvariantSmart(); } }
        public List<string> ProductParentCategoryCodes { get; set; }
        public int Quantity { get; set; }
        public List<ProductFeature> ProductFeatures { get; set; }
        public List<Product> Children { get; set; }
    }
}