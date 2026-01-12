using Newtonsoft.Json;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNBalanceInfo
    {
        [JsonProperty("balance")]
        public float Balance { get; set; }

        [JsonProperty("balance_net")]
        public float BalanceNet { get; set; }

        [JsonProperty("tax_percentage")]
        public string TaxPercentage { get; set; }
    }
}
