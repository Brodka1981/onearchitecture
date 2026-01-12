using System.Collections.Generic;
using System.Net.Http;

namespace HttClientBase
{
    public class HttpClientRequest<TIn>
    {
        public Dictionary<string, string> AdditionalHeaders { get; set; }
        public string ContentType { get; set; } = "application/json"; //"MediaTypeNames.Application.Json;
        public HttpMethod Method { get; set; }
        public TIn Param { get; set; }
        public string Url { get; set; }
    }
}
