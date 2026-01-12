using System.Collections.Generic;
using System.Net.Http.Headers;

namespace HttClientBase
{
    public static class HttpExtensions
    {
        public static Dictionary<string, string> ToDictionary(this HttpResponseHeaders headers)
        {
            var result = new Dictionary<string, string>();
            if (headers != null)
            {
                foreach (var header in headers)
                {
                    if (!result.ContainsKey(header.Key))
                        result.Add(header.Key, string.Join(",", header.Value));
                }
            }

            return result;
        }
    }
}