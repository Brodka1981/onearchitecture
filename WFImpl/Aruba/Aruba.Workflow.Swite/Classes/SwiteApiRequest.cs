using System.Collections.Specialized;
using System.Linq;
using System.Net;

namespace Aruba.Workflow.Swite
{
    public class SwiteApiRequest
    {
        public string AuthToken { get; set; }

        public void SetToHttpRequestHeaders(WebHeaderCollection webHeaderCollection, string token)
        {
            webHeaderCollection.Clear();
            SetHttpRequestHeaderValue(webHeaderCollection, "Content-Type", "application/json");
            webHeaderCollection[HttpRequestHeader.Authorization] = "Bearer " + token;
        }

        private static void SetHttpRequestHeaderValue(NameValueCollection webHeaderCollection, string key, string value)
        {
            if (webHeaderCollection.AllKeys.Contains(key))
                webHeaderCollection.Remove(key);
            webHeaderCollection.Add(key, value);
        }
    }

    public class SwiteApiRequest<T> : SwiteApiRequest
    {
        public T Body { get; set; }
    }
}