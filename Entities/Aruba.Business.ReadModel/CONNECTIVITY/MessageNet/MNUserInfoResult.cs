using Newtonsoft.Json;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNUserInfoResult
    {
        [JsonProperty("userid")]
        public string UserId { get; set; }

        [JsonProperty("documents")]
        public Dictionary<string, MNDocumentInfo> Documents { get; set; }

        //[JsonProperty("stato")]
        //public string Status { get; set; }

        //[JsonProperty("descr_stato")]
        //public string StatusDescription { get; set; }

        //[JsonProperty("password")]
        //public string Password { get; set; }

        [JsonProperty("uri")]
        public List<MNUriInfo> Uris { get; set; }

        [JsonProperty("balance")]
        public MNBalanceInfo Balance { get; set; }

        [JsonProperty("attivo")]
        public string IsActive { get; set; } // "1" = true

        [JsonProperty("prepagato")]
        public string IsPrepaid { get; set; } // "1" = true

        [JsonProperty("privacy_log_voip")]
        public string IsPrivacyLogVoip { get; set; } // "1" = true

        [JsonProperty("note")]
        public string Note { get; set; }
    }
}
