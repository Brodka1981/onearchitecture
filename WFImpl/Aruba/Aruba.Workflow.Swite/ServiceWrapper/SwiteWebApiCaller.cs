using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Text;
using System.Web;
using Newtonsoft.Json;

namespace Aruba.Workflow.Swite
{
    public enum SwiteWebApiType
    {
        SwiteInt,
        SwiteExt
    }
    
    public class SwiteWebApiCaller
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

        private class WebClientEx : WebClient
        {
            private int? TimeoutSec { get; set; }

            public WebClientEx()
            {

            }

            public WebClientEx(int? timeOutSec)
            {
                TimeoutSec = timeOutSec;
            }

            protected override WebRequest GetWebRequest(Uri uri)
            {
                var w = base.GetWebRequest(uri);
                if (TimeoutSec.HasValue)
                    if (w != null) w.Timeout = TimeoutSec.Value*1000;
                return w;
            }
        }

        public SwiteWebApiCaller(SwiteWebApiType type)
        {
            UrlWebApi = ConfigurationManager.AppSettings[string.Format("{0}_UrlWebApi", type)];
            var timeoutParameter = ConfigurationManager.AppSettings["WebApiCallerTimeOutSec"];
            TimeoutSec = !string.IsNullOrEmpty(timeoutParameter) ? (int?) Convert.ToInt32(timeoutParameter) : null;
        }
        public SwiteApiResponse<SwiteAuthResponse> Authenticate(SwiteApiRequest<SwiteAuthRequest> apiRequest)
        {
            var apiResponse = new SwiteApiResponse<SwiteAuthResponse>();
            using (var client = new WebClientEx(TimeoutSec))
            {
                client.BaseAddress = UrlWebApi;
                client.Encoding = Encoding.UTF8;

                var requestUri = "GetTokenAdmin";
                var requestData = apiRequest.Body.ToString();
                var responseString = client.UploadString(requestUri, requestData);

                apiResponse.Body = JsonConvert.DeserializeObject<SwiteAuthResponse>(responseString);
                apiResponse.Success = true;
            }
            return apiResponse;
        }

        public SwiteApiResponse<TOut> CallEncodedWebApiGet<TOut>(SwiteApiRequest apiRequest, string uri, IDictionary<string, string> parameters = null)
        {
            var apiResponse = new SwiteApiResponse<TOut>();

            using (var client = new WebClientEx(TimeoutSec))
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

        public SwiteApiResponse<TOut> CallEncodedWebApiPost<TIn, TOut>(SwiteApiRequest<TIn> apiRequest, string uri, IDictionary<string, string> parameters = null)
        {
            return UploadData<TIn, TOut>(apiRequest, uri, "POST", parameters);
        }

        public SwiteApiResponse<TOut> CallEncodedWebApiPut<TIn, TOut>(SwiteApiRequest<TIn> apiRequest, string uri, IDictionary<string, string> parameters = null)
        {
            return UploadData<TIn, TOut>(apiRequest, uri, "PUT", parameters);
        }

        public SwiteApiResponse<TOut> CallEncodedWebApiDelete<TIn,TOut>(SwiteApiRequest<TIn> apiRequest, string uri, IDictionary<string, string> parameters = null)
        {
            return UploadData<TIn, TOut>(apiRequest, uri, "DELETE", parameters);
        }

        private SwiteApiResponse<TOut> UploadData<TIn, TOut>(SwiteApiRequest<TIn> apiRequest, string uri, string httpMethod, IDictionary<string, string> parameters)
        {
            var apiResponse = new SwiteApiResponse<TOut>();
            using (var client = new WebClientEx(TimeoutSec))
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
    }
}