using Newtonsoft.Json;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNActivateUriResult
    {
        [JsonProperty("is_special")]
        public int IsSpecial { get; set; }

        [JsonProperty("descrizione_listino")]
        public string DescrizioneListino { get; set; }

        [JsonProperty("cli")]
        public string Cli { get; set; }

        [JsonProperty("geografico")]
        public GeograficoActivateUri Geografico { get; set; }

        [JsonProperty("data_cambio_listino")]
        public string DataCambioListino { get; set; }

        [JsonProperty("delivery_email")]
        public string DeliveryEmail { get; set; }

        [JsonProperty("userid")]
        public string UserId { get; set; }

        [JsonProperty("listino")]
        public string Listino { get; set; }

        [JsonProperty("numero_virtuale")]
        public string NumeroVirtuale { get; set; }

        [JsonProperty("uri")]
        public string Uri { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("allowed_cli")]
        public List<string> AllowedCli { get; set; }

        [JsonProperty("show_cli")]
        public string ShowCli { get; set; }

        [JsonProperty("box")]
        public string Box { get; set; }
    }
    public class GeograficoActivateUri
    {
    }
}
