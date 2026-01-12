using Newtonsoft.Json;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNUploadDocumentResult
    {
        [JsonProperty("uploaded")]
        public string DocumentId { get; set; }
    }
}
