using Newtonsoft.Json;

namespace Aruba.Business.ReadModel
{
    public class Office365StatisticItem
    {
        public int OfferTypeId { get; set; }

        public string OfferType { get; set; }
        public int TotActive { get; set; }
        public int TotSold { get; set; }
        public int TotExpiring { get; set; }
        public int TotRenewed { get; set; }
        public decimal SoldAmount { get; set; }

        [JsonIgnore]
        public bool IsExpiring { get; set; }
        [JsonIgnore]
        public bool IsRenewed { get; set; }
    }
}
