using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsProductFeature
    {
        public string Code { get; set; }
        public string Value { get; set; }
        public CloudDcsProductFeature() { }

        public CloudDcsProductFeature(ProductFeature productFeature)
        {
            Code = productFeature.ProductFeatureCode;
            Value = productFeature.Value;
        }
    }
}
