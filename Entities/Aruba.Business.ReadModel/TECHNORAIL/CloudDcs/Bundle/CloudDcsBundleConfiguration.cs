using Aruba.Business.ReadModel.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Aruba.Business.ReadModel.TECHNORAIL.CloudDcs.Bundle
{
    public class CloudDcsBundleConfiguration
    {

        public string BundleConfigurationCode { get; set; }
        public string ProductCode { get; set; }
        public int Quantity { get; set; }
        [JsonConverter(typeof(StringEnumConverter))]
        public MyDatacenterModuleType ModuleType { get; set; }
        public decimal Price { get; set; }
    }
}
