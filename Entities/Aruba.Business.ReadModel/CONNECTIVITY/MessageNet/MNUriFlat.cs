using Newtonsoft.Json;
using System;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNUriFlat
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("uri")]
        public string Uri { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("configuration")]
        public int FlatId { get; set; }

        [JsonProperty("configuration_name")]
        public string FlatName { get; set; }

        [JsonProperty("end_date")]
        public DateTime? EndDate { get; set; }
    }
}
