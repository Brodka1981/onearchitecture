using System.Globalization;
using System.Net.Mime;
using System.Text;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using System;

namespace HttClientBase
{
    public class HttpClientService
    {
        private readonly HttpClient httpClient;

        public HttpClientService(HttpClient client)
        {
            httpClient = client;
        }

        public async Task<HttpClientResponse<TReturn>> GetRequestAsync<TParam, TReturn>(HttpClientRequest<TParam> request)
        {
            if (request != null)
                request.Method = HttpMethod.Get;

            return await SendRequestAsync<TParam, TReturn>(request, null).ConfigureAwait(false);
        }
        public async Task<HttpClientResponse<TReturn>> PostRequestAsync<TParam, TReturn>(HttpClientRequest<TParam> request, JsonSerializerSettings jsonSerializerSettings = null)
        {
            if (request != null)
                request.Method = HttpMethod.Post;

            return await SendRequestAsync<TParam, TReturn>(request, jsonSerializerSettings).ConfigureAwait(false);
        }
        public async Task<HttpClientResponse<TReturn>> PutRequestAsync<TParam, TReturn>(HttpClientRequest<TParam> request, JsonSerializerSettings jsonSerializerSettings = null)
        {
            if (request != null)
                request.Method = HttpMethod.Put;

            return await SendRequestAsync<TParam, TReturn>(request, jsonSerializerSettings).ConfigureAwait(false);
        }
        public async Task<HttpClientResponse<TReturn>> DeleteRequestAsync<TParam, TReturn>(HttpClientRequest<TParam> request, JsonSerializerSettings jsonSerializerSettings = null)
        {
            if (request != null)
                request.Method = HttpMethod.Delete;

            return await SendRequestAsync<TParam, TReturn>(request, jsonSerializerSettings).ConfigureAwait(false);
        }

        private async Task<HttpClientResponse<TReturn>> SendRequestAsync<TParam, TReturn>(HttpClientRequest<TParam> request, JsonSerializerSettings jsonSerializerSettings)
        {
            #region Mandatory params

            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (string.IsNullOrWhiteSpace(request.Url))
            {
                throw new ArgumentNullException(nameof(request.Url));
            }

            if (request.Method == null)
            {
                throw new ArgumentNullException(nameof(request.Method));
            }

            if (string.IsNullOrWhiteSpace(request.ContentType))
            {
                throw new ArgumentNullException(nameof(request.ContentType));
            }

            #endregion

            var response = new HttpClientResponse<TReturn>();

            try
            {
                // Headers
                if (request.AdditionalHeaders != null && request.AdditionalHeaders.Count > 0)
                {
                    foreach (var header in request.AdditionalHeaders)
                    {
                        httpClient.DefaultRequestHeaders.TryAddWithoutValidation(header.Key, header.Value);
                    }
                }

                var httpRequestMessage = new HttpRequestMessage(request.Method, request.Url);

                if (request.Param != null)
                {
                    jsonSerializerSettings = new JsonSerializerSettings();

                    var content = JsonConvert.SerializeObject(request.Param, jsonSerializerSettings);

                    if (!string.IsNullOrWhiteSpace(content))
                    {
                        httpRequestMessage.Content = new StringContent(content, Encoding.UTF8, request.ContentType);
                        httpRequestMessage.Content.Headers.Remove("Content-Type");
                        httpRequestMessage.Content.Headers.Add("Content-Type", request.ContentType);
                    }
                }

                var httpResponse = await httpClient.SendAsync(httpRequestMessage).ConfigureAwait(false);

                string body = null;

                if (httpResponse.Content != null)
                {
                    body = await httpResponse.Content.ReadAsStringAsync().ConfigureAwait(false);
                }

                // If the status is not a successful one, throw an exception with custom message
                if (!httpResponse.IsSuccessStatusCode)
                {
                    var msg = string.Format(CultureInfo.InvariantCulture, "Codice: {0} Messaggio: {1}", httpResponse.StatusCode, body);
                    var responseJson = JsonConvert.SerializeObject(httpResponse);

                    throw new HttpExceptionExt(msg, responseJson, body, httpResponse.StatusCode);
                }

                if (body != null)
                {
                    if (request.ContentType == MediaTypeNames.Text.Html)
                        response.Content = (TReturn)Convert.ChangeType(body, typeof(TReturn), CultureInfo.InvariantCulture);
                    else
                        response.Content = JsonConvert.DeserializeObject<TReturn>(body);
                }

                if (httpResponse.Headers != null)
                {
                    response.Headers = httpResponse.Headers.ToDictionary();
                }
            }
            catch (AggregateException agex)
            {
                throw agex.Flatten();
            }
            catch (TaskCanceledException tce)
            {
                throw new ApplicationException(
                    string.Format($"Request to {request.Url} canceled after {httpClient.Timeout} milliseconds", 732, tce));
            }

            return response;
        }
    }
}
