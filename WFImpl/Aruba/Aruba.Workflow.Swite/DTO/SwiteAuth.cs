using Newtonsoft.Json;

namespace Aruba.Workflow.Swite
{
    public class SwiteAuthRequest
    {
        public string ApiKey { get; set; }
        public string ApiPassword { get; set; }

        public override string ToString()
        {
            return string.Format("apiKey={0}&apiPassword={1}&grant_type=password", ApiKey, ApiPassword);
        }
    }

    public class SwiteAuthResponse
    {
        [JsonProperty(PropertyName = "access_token")]
        public string AccessToken { get; set; }

        [JsonProperty(PropertyName = "token_type")]
        public string TokenType { get; set; }

        [JsonProperty(PropertyName = "expires_in")]
        public int ExpiresIn { get; set; }
    }
}