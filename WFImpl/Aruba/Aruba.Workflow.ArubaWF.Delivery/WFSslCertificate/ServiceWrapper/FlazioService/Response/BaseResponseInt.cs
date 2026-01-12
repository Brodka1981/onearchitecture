using Newtonsoft.Json;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class BaseResponseInt
    {
        [JsonProperty("result")]
        public bool Result { get; set; }


        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("error")]
        public ErrorResp Error { get; set; }
    }

    public class ErrorResp
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }
    }
}