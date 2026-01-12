
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.TECHNORAIL.CloudDcs.Bundle
{
    public class CloudDcsBundleConfigurationContent
    {

        public string BundleCode { get; set; }
        public List<BundleService> BundleServices { get; set; } = new List<BundleService>();
    }

    public class BundleService
    {
        public string ProductCode { get; set; }
        public int Quantity { get; set; }
    }
}
