using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.C4C
{
    public class RestPayloadSerializer
    {
        public string SerializeRequest(HttpRequestMessage request, string content = null)
        {
            if (request == null) return null;

            var stringBuilder = new StringBuilder();

            stringBuilder.Append($"Method: {request.Method}");
            stringBuilder.AppendLine();

            stringBuilder.Append($"RequestUri: {request.RequestUri.ToString()}");
            stringBuilder.AppendLine();

            stringBuilder.Append($"Version: {request.Version}");
            stringBuilder.AppendLine();
            stringBuilder.AppendLine();

            var headers = new List<KeyValuePair<string, IEnumerable<string>>>();
            if (request.Headers != null)
            {
                headers.AddRange(request.Headers.ToList());
            }
            if (request.Content != null && request.Content.Headers != null)
            {
                headers.AddRange(request.Content.Headers.ToList());
            }

            stringBuilder.Append("Headers:");
            stringBuilder.AppendLine();
            stringBuilder.Append(SerializeHeaders(headers));
            stringBuilder.AppendLine();
            stringBuilder.AppendLine();

            stringBuilder.Append("Body:");
            stringBuilder.AppendLine();
            stringBuilder.Append(content ?? SerializeContent(request.Content));

            return stringBuilder.ToString();
        }

        public string SerializeResponse(HttpResponseMessage response, string content = null)
        {
            if (response == null) return null;

            var stringBuilder = new StringBuilder();

            stringBuilder.Append($"StatusCode: {(int)response.StatusCode}");
            stringBuilder.AppendLine();

            stringBuilder.Append($"ReasonPhrase: {response.ReasonPhrase}");
            stringBuilder.AppendLine();

            stringBuilder.Append($"Version: {response.Version}");
            stringBuilder.AppendLine();
            stringBuilder.AppendLine();

            var headers = new List<KeyValuePair<string, IEnumerable<string>>>();
            if (response.Headers != null)
            {
                headers.AddRange(response.Headers.ToList());
            }
            if (response.Content != null && response.Content.Headers != null)
            {
                headers.AddRange(response.Content.Headers.ToList());
            }

            stringBuilder.Append("Headers:");
            stringBuilder.AppendLine();
            stringBuilder.Append(SerializeHeaders(headers));
            stringBuilder.AppendLine();
            stringBuilder.AppendLine();

            stringBuilder.Append("Body:");
            stringBuilder.AppendLine();
            stringBuilder.Append(content ?? SerializeContent(response.Content));

            return stringBuilder.ToString();
        }

        private static string SerializeHeaders(List<KeyValuePair<string, IEnumerable<string>>> headers)
        {
            if (headers == null) return null;

            var stringBuilder = new StringBuilder();

            foreach (KeyValuePair<string, IEnumerable<string>> httpHeader in headers)
            {
                bool isAuthorizationHeader = string.Equals(httpHeader.Key, "Authorization", StringComparison.InvariantCultureIgnoreCase);

                foreach (string headerValue in httpHeader.Value)
                {
                    stringBuilder.Append($"{httpHeader.Key}: {(!isAuthorizationHeader ? headerValue : "[redacted]")}").AppendLine();
                }
            }

            return stringBuilder.ToString();
        }

        public string SerializeContent(HttpContent content)
        {
            if (content == null) return null;

            string result;
            try
            {
                result = content.ReadAsStringAsync().GetAwaiter().GetResult();
            }
            catch
            {
                result = null;
            }

            return result;
        }
    }
}
