using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class SsoResponse
    {
        public string HttpUrl { get; set; }
        public string HttpMethod { get; set; } //GET, POST
        public bool HasInternalToken { get; set; }
        public string AuthToken { get; set; }
        public Dictionary<string, string> ActionParameters { get; set; }
        public AuthResult AuthResult { get; set; }
    }
}
