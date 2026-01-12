using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNPortabilityDocumentInfo
    {
        [JsonProperty("id")]
        public string DocumentId { get; set; }

        [JsonProperty("id_np")]
        public string PortabilityId { get; set; }

        [JsonProperty("tipo")]
        public string Type { get; set; }

        [JsonProperty("data")]
        public DateTime CreationDate { get; set; }

        [JsonProperty("scadenza")]
        public DateTime ExpirationDate { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("stato")]
        public string StatusCode { get; set; }

        [JsonProperty("motivo_rifiuto")]
        public string RejectedReason { get; set; }

        [JsonProperty("valido")]
        public string IsValid { get; set; } // "1" = true

        //[JsonProperty("files")]
        //public List<MNPortabilityFileInfo> Files { get; set; }
    }
}
