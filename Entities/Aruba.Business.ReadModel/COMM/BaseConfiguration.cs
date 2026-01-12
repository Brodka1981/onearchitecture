using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class BaseConfiguration
    {
        public string MainProductCode { get; set; }
        public string CategoryCode { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public List<BaseConfigurationProduct> Products { get; set; }
    }
}