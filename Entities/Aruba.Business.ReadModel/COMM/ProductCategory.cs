using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProductCategory
    {
        public int? ProductCategoryID { get; set; }
        public string ProductCategoryCode { get; set; }
        public string Name { get; set; }

        public List<ProductCategory> Children { get; set; }
    }
}
