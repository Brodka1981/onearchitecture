using Newtonsoft.Json;

namespace Aruba.Business.ReadModel
{
    public class GetTokenRequest
    {
        [JsonProperty("grant_type")]
        public string GrantType { get; set; }

        [JsonProperty("client_id")]
        public string ClientID { get; set; }

        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("actor_user")]
        public string ActorUser { get; set; }

        [JsonProperty("actor_pwd")]
        public string ActorPwd { get; set; }

        [JsonProperty("scope")]
        public string Scope { get; set; }

        [JsonProperty("actor")]
        public string Actor { get; set; }
    }
}
