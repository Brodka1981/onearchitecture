using Newtonsoft.Json;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNUploadDocumentNpResult
    {
        [JsonProperty("uploaded")]
        public string DocumentId { get; set; }
    }
}
