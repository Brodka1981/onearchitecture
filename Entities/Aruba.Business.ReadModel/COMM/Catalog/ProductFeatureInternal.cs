using System;

namespace Aruba.Business.ReadModel
{
    public class ProductFeatureInternal : ProductFeature
    {
        public int ProductFeatureID { get; set; }
        public int? ProductID { get; set; }
        public int? ProductVariantID { get; set; }
    }
}