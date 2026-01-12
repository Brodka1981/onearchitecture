using Newtonsoft.Json;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNBindAddressToNumberResult
    {
        [JsonProperty("data_ass")]
        public string DataAss { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("numero")]
        public string Numero { get; set; }

        [JsonProperty("domicilio")]
        public DomicilioBindAddressToNumber Domicilio { get; set; }

        [JsonProperty("userid")]
        public string Userid { get; set; }

        [JsonProperty("auto_update")]
        public string AutoUpdate { get; set; }

        [JsonProperty("uri")]
        public UriBindAddressToNumber Uri { get; set; }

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

    public class UriBindAddressToNumber
    {
        [JsonProperty("is_special")]
        public int IsSpecial { get; set; }

        [JsonProperty("descrizione_listino")]
        public string DescrizioneListino { get; set; }

        [JsonProperty("cli")]
        public string Cli { get; set; }

        [JsonProperty("geografico")]
        public GeograficoBindAddressToNumber Geografico { get; set; }

        [JsonProperty("userid")]
        public string Userid { get; set; }

        [JsonProperty("delivery_email")]
        public string DeliveryEmail { get; set; }

        [JsonProperty("data_cambio_listino")]
        public string DataCambioListino { get; set; }

        [JsonProperty("listino")]
        public string Listino { get; set; }

        [JsonProperty("uri")]
        public string UriProperty { get; set; }

        [JsonProperty("numero_virtuale")]
        public string NumeroVirtuale { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("deviazione")]
        public DeviazioneBindAddressToNumber Deviazione { get; set; }

        [JsonProperty("allowed_cli")]
        public List<string> AllowedCli { get; set; }

        [JsonProperty("show_cli")]
        public string ShowCli { get; set; }

        [JsonProperty("box")]
        public string Box { get; set; }
    }

    public class GeograficoBindAddressToNumber
    {
        public Dictionary<string, GeograficoContentBindAddressToNumber> GeograficoContent { get; set; }
    }

    public class GeograficoContentBindAddressToNumber
    {
        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("stato")]
        public string Stato { get; set; }

        [JsonProperty("pool")]
        public string Pool { get; set; }

        [JsonProperty("prefisso")]
        public string Prefisso { get; set; }
    }

    public class DeviazioneBindAddressToNumber
    {
        [JsonProperty("virtuale")]
        public string Virtuale { get; set; }

        [JsonProperty("segreteria")]
        public string Segreteria { get; set; }

        [JsonProperty("numero")]
        public string Numero { get; set; }

        [JsonProperty("incondizionato")]
        public string Incondizionato { get; set; }

        [JsonProperty("occupato")]
        public int Occupato { get; set; }

        [JsonProperty("non_registrato")]
        public int NonRegistrato { get; set; }

        [JsonProperty("non_risposto")]
        public int NonRisposto { get; set; }

        [JsonProperty("ringing_time")]
        public int RingingTime { get; set; }
    }

    public class DomicilioBindAddressToNumber
    {
        [JsonProperty("cap")]
        public string Cap { get; set; }

        [JsonProperty("province")]
        public string Province { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("town")]
        public string Town { get; set; }
    }
}

