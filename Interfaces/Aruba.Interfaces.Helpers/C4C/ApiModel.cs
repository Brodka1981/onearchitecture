using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.C4C
{
    public class ApiResult
    {
        public string RequestPayload { get; set; }        
        public string ResponsePayload { get; set; }
        public string ResponseContent { get; set; }
        public HttpStatusCode ResponseStatus { get; set; }
        public bool? IsValidDataResult { get; set; }
        public bool IsSuccess { get; set; }
        public string FaultMessage { get; set; }        
    }

    public class ApiResult<TData> : ApiResult
    {
        public TData ResultData { get; set; }
    }

    internal sealed class TokenResponse
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("expires_in")]
        public long? Expires { get; set; }
        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        [JsonProperty("scope")]
        public string Scope { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonIgnore]
        public bool IsValid => string.IsNullOrEmpty(Error);

        [JsonIgnore]
        private DateTime CreateTime;

        TokenResponse()
        {
            CreateTime = DateTime.UtcNow;
        }

        private static TimeSpan TimeInAdvance = TimeSpan.FromMinutes(5);
                
        internal string GetValidAccessToken()
        {
            if (string.IsNullOrEmpty(AccessToken))
                return null;

            TimeSpan leftDuration = CreateTime.AddSeconds(Expires ?? 0) - DateTime.UtcNow;
            if (leftDuration < TimeInAdvance)
                return null;

            return AccessToken;
        }
    }

    public class C4CFlexibleDocument
    {
        public string FileName { get; set; }
        public string Key { get; set; }
        public string Code { get; set; }
        public DateTime DateTime { get; set; }    
    }

}
