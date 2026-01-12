
using Newtonsoft.Json;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class AddSSLResponseInt
    {
        [JsonProperty("result")]
        public bool Result { get; set; }
        
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("Data")]
        public string[] Data { get; set; }
        
        [JsonProperty("error")] 
        public ErrorResp Error { get; set; }
    }
}


