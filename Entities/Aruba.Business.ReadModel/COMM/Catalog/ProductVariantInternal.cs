using System;

namespace Aruba.Business.ReadModel
{
    public class ProductVariantInternal : ProductVariant
    {
        public int ProductVariantID { get; set; }
        public int ProductID { get; set; }
    }
}