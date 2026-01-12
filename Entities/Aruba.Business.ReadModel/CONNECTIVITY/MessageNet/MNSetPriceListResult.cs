using Newtonsoft.Json;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNSetPriceListResult
    {
        [JsonProperty("price_list_changed")]
        public MNPriceListChanged PriceListChanged { get; set; }
    }

    public class MNPriceListChanged
    {
        [JsonProperty("id_listino")]
        public int PriceListId { get; set; }
    }
}
