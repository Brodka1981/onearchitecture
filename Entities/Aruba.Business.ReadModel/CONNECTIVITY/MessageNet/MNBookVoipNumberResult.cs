using Newtonsoft.Json;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNBookVoipNumberResult
    {
        [JsonProperty("data_ass")]
        public string DataAss { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("numero")]
        public string Numero { get; set; }

        [JsonProperty("domicilio")]
        public DomicilioBookVoipNumber Domicilio { get; set; }

        [JsonProperty("userid")]
        public string Userid { get; set; }

        [JsonProperty("auto_update")]
        public string AutoUpdate { get; set; }

        [JsonProperty("uri")]
        public UriVoipNumber Uri { get; set; }

        [JsonProperty("stato")]
        public string Stato { get; set; }

        [JsonProperty("pool")]
        public string Pool { get; set; }

        [JsonProperty("migration_code")]
        public string MigrationCode { get; set; }

        [JsonProperty("prefisso")]
        public string Prefisso { get; set; }

        [JsonProperty("data_scad")]
        public object DataScad { get; set; }

        [JsonProperty("elenco")]
        public string Elenco { get; set; }
    }

    public class UriVoipNumber
    {
    }

    public class DomicilioBookVoipNumber
    {
    }

}
