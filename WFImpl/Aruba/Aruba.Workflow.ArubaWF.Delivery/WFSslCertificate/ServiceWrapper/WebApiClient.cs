using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper
{
    public class WebApiClientResponse
    {
        public bool Success { get; set; }
        public Exception Exception { get; set; }
    }

    public class WebApiClientResponse<T> : WebApiClientResponse
    {
        public T Body { get; set; }
    }

    public class WebApiClientRequest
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

    public class WebApiClientRequest<T> : WebApiClientRequest
    {
        public T Body { get; set; }
    }

    public class WebApiClient
    {

        private string _urlWebApi;
        private string UrlWebApi
        {
            get { return _urlWebApi; }
            set
            {
                _urlWebApi = value;
                if (!string.IsNullOrEmpty(_urlWebApi))
                    if (!_urlWebApi.EndsWith("/"))
                        _urlWebApi += "/";
            }
        }

        private int? TimeoutSec { get; set; }

        public WebApiClient(string urlConfigKey, int? timeout = null)
        {
            UrlWebApi = ConfigurationManager.AppSettings[urlConfigKey];
            TimeoutSec = timeout != null ? timeout : null;
        }

        public WebApiClientResponse<TOut> CallEncodedWebApiPost<TIn, TOut>(WebApiClientRequest<TIn> apiRequest, string uri, IDictionary<string, string> parameters = null)
        {
            return UploadData<TIn, TOut>(apiRequest, uri, "POST", parameters);
        }

        public WebApiClientResponse<TOut> CallEncodedWebApiPut<TIn, TOut>(WebApiClientRequest<TIn> apiRequest, string uri, IDictionary<string, string> parameters = null)
        {
            return UploadData<TIn, TOut>(apiRequest, uri, "PUT", parameters);
        }

        public WebApiClientResponse<TOut> CallEncodedWebApiDelete<TIn, TOut>(WebApiClientRequest<TIn> apiRequest, string uri, IDictionary<string, string> parameters = null)
        {
            return UploadData<TIn, TOut>(apiRequest, uri, "DELETE", parameters);
        }

        public WebApiClientResponse<TOut> CallEncodedWebApiGet<TOut>(WebApiClientRequest apiRequest, string uri, IDictionary<string, string> parameters = null)
        {
            var apiResponse = new WebApiClientResponse<TOut>();

            using (var client = new WebClientInt(TimeoutSec))
            {
                client.BaseAddress = UrlWebApi;
                client.Encoding = Encoding.UTF8;

                apiRequest.SetToHttpRequestHeaders(client.Headers, apiRequest.AuthToken);

                var requestUri = uri + ConvertParameters(parameters);
                var responseString = client.DownloadString(requestUri);

                apiResponse.Body = JsonConvert.DeserializeObject<TOut>(responseString);
                apiResponse.Success = true;
            }

            return apiResponse;
        }

        private WebApiClientResponse<TOut> UploadData<TIn, TOut>(WebApiClientRequest<TIn> apiRequest, string uri, string httpMethod, IDictionary<string, string> parameters)
        {
            var apiResponse = new WebApiClientResponse<TOut>();
            using (var client = new WebClientInt(TimeoutSec))
            {
                client.BaseAddress = UrlWebApi;
                client.Encoding = Encoding.UTF8;

                apiRequest.SetToHttpRequestHeaders(client.Headers, apiRequest.AuthToken);

                var requestUri = uri + ConvertParameters(parameters);
                var requestData = JsonConvert.SerializeObject(apiRequest.Body);
                var responseString = client.UploadString(requestUri, httpMethod, requestData);

                apiResponse.Body = JsonConvert.DeserializeObject<TOut>(responseString);
                apiResponse.Success = true;
            }
            return apiResponse;
        }

        private static string ConvertParameters(IDictionary<string, string> parameters)
        {
            var url = "";
            if (parameters != null && parameters.Count > 0)
            {
                url += "?";
                foreach (var param in parameters)
                {
                    url += param.Key + "=" + HttpUtility.UrlEncode(param.Value) + "&";
                }

                url = url.Remove(url.Length - 1);
            }
            return url;
        }


        private class WebClientInt : WebClient
        {
            private int? TimeoutSec { get; set; }

            public WebClientInt()
            {

            }

            public WebClientInt(int? timeOutSec)
            {
                TimeoutSec = timeOutSec;
            }

            protected override WebRequest GetWebRequest(Uri uri)
            {
                var w = base.GetWebRequest(uri);
                if (TimeoutSec.HasValue)
                    if (w != null) w.Timeout = TimeoutSec.Value * 1000;
                return w;
            }
        }
    }
}
