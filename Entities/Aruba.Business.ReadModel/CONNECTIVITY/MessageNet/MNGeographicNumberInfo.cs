using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNGeographicNumberInfo
    {
        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("stato")]
        public string Status { get; set; }

        [JsonProperty("pool")]
        public string Pool { get; set; }

        [JsonProperty("prefisso")]
        public string Prefix { get; set; }
    }
}
