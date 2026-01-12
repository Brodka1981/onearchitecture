using Newtonsoft.Json;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNAvailableFlatsResult
    {
        public List<AvaliableFlat> Flats { get; set; }
    }

    public class AvaliableFlat
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("cac")]
        public int? Cac { get; set; }

        [JsonProperty("standard")]
        public int? Standard { get; set; }
    }
}
