using Newtonsoft.Json;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNDocumentInfo
    {
        [JsonProperty("tipo")]
        public string Type { get; set; }

        [JsonProperty("stato")]
        public string Status { get; set; }

        [JsonProperty("descr_stato")]
        public string StatusDescription { get; set; }

        [JsonProperty("valido")]
        public string IsValid { get; set; } // "1" == true
    }
}
