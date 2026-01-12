using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace Aruba.WebApi.Client
{
    public class Utilities
    {
        public static void SetHttpRequestHeaders(WebHeaderCollection httpRequestHeaders, Dictionary<string, string> headers, AuthenticationHeader authentication)
        {
            httpRequestHeaders.Clear();
            SetHttpRequestHeaderValue(httpRequestHeaders, "content-type", "application/json");

            if (authentication != null)
                httpRequestHeaders[HttpRequestHeader.Authorization] = string.Format("{0} {1}", authentication.Scheme, authentication.Parameter);

            if (headers != null)
            {
                foreach (var item in headers)
                    SetHttpRequestHeaderValue(httpRequestHeaders, item.Key, item.Value);
            }
        }

        private static void SetHttpRequestHeaderValue(WebHeaderCollection httpRequestHeaders, string key, string value)
        {
            if (httpRequestHeaders.AllKeys.Contains(key))
                httpRequestHeaders.Remove(key);
            httpRequestHeaders.Add(key, value);
        }
    }
}
