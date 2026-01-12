using Newtonsoft.Json;
using System;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNPortabilityInfoResult
    {
        [JsonProperty("contract_date")]
        public DateTime ContractDate { get; set; }

        [JsonProperty("userid")]
        public string UserId { get; set; }

        // ...

        [JsonProperty("migration_code")]
        public string MigrationCode { get; set; }

        // ...

        [JsonProperty("mnet_status")]
        public string Status { get; set; }

        [JsonProperty("reject_reason")]
        public string RejectReason { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }
    }
}
