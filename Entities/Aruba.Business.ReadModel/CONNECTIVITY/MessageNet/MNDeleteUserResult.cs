using Newtonsoft.Json;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MessageNet
{
    public class MNDeleteUserResult
    {
        [JsonProperty("user_deleted")]
        public bool UserDeleted { get; set; }
    }
}
