using Newtonsoft.Json;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNAddFlatResult
    {
        [JsonProperty("flat")]
        public MNUriFlat Flat { get; set; }
    }
}
