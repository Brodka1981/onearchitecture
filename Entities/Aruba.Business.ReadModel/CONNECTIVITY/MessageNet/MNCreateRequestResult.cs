using Newtonsoft.Json;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNCreateRequestResult
    {
        [JsonProperty("contract_date")]
        public string ContractDate { get; set; }

        [JsonProperty("userid")]
        public string Userid { get; set; }

        [JsonProperty("place")]
        public string Place { get; set; }

        [JsonProperty("surname_company_name")]
        public string SurnameCompanyName { get; set; }

        [JsonProperty("isdn")]
        public string Isdn { get; set; }

        [JsonProperty("gnr")]
        public string Gnr { get; set; }

        [JsonProperty("op_donor")]
        public string OpDonor { get; set; }

        [JsonProperty("house_number")]
        public string HouseNumber { get; set; }

        [JsonProperty("migration_code")]
        public string MigrationCode { get; set; }

        [JsonProperty("ti_status")]
        public object TiStatus { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("mnet_status")]
        public string MnetStatus { get; set; }

        [JsonProperty("expected_date")]
        public object ExpectedDate { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("cf_pi")]
        public string CfPi { get; set; }

        [JsonProperty("cod_istat")]
        public string CodIstat { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("ported_number")]
        public string PortedNumber { get; set; }

        [JsonProperty("service")]
        public string Service { get; set; }

        [JsonProperty("additional_numbers")]
        public string AdditionalNumbers { get; set; }

        [JsonProperty("sent_date")]
        public object SentDate { get; set; }

        [JsonProperty("confirm_date")]
        public object ConfirmDate { get; set; }

        [JsonProperty("op_donating")]
        public string OpDonating { get; set; }

        [JsonProperty("prefix")]
        public string Prefix { get; set; }

        [JsonProperty("uri")]
        public object Uri { get; set; }
    }
}
