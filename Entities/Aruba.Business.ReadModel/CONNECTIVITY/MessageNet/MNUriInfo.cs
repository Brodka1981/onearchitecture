using Newtonsoft.Json;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNUriInfo
    {
        [JsonProperty("uri")]
        public string Uri { get; set; }

        [JsonProperty("userid")]
        public string UserId { get; set; }

        [JsonProperty("cli")]
        public string Cli { get; set; }

        [JsonProperty("numero_virtuale")]
        public string VirtualNumber { get; set; }

        [JsonProperty("geografico")]
        public Dictionary<string, MNGeographicNumberInfo> GeographicNumbers { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("listino")]
        public string PriceListId { get; set; }

        [JsonProperty("descrizione_listino")]
        public string PriceListDescription { get; set; }
    }
}
