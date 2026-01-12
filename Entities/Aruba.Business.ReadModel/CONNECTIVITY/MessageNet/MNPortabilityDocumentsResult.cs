using Newtonsoft.Json;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNPortabilityDocumentsResult
    {
        [JsonProperty("documents")]
        public List<MNPortabilityDocumentInfo> Documents { get; set; }
    }
}
