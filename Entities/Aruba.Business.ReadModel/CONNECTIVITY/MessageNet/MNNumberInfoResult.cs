using Newtonsoft.Json;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNNumberInfoResult
    {
        [JsonProperty("userid")]
        public string UserId { get; set; }

        [JsonProperty("migration_code")]
        public string MigrationCode { get; set; }
    }
}
