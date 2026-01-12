using Newtonsoft.Json;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNAddUserCreditResult
    {
        /// <summary>
        /// New credit without VAT
        /// </summary>
        [JsonProperty("new_credit")]
        public float NewCredit { get; set; }
    }
}
