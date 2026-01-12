using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;

namespace Aruba.WebApi.Client
{
    public class WebApiCaller
    {
        public enum enWebApiUrlType
        {
            Common,
            DcServices,
            Hosting,
            ESecurity,
            Cloud,
            Delivery,
            CommonServices,
            Operator,
            CustArea,
            CustAreaPec,
            Infrastructure,
            ReverseDNS,
            Voucher,
            DNS,
            Sms,
            Office365,
            Notifications,
            Connectivity
        }

        private string _urlWebApi;
        public string UrlWebApi
        {
            get
            {
                return _urlWebApi;
            }
            set
            {
                _urlWebApi = value;
                if (!string.IsNullOrEmpty(_urlWebApi))
                    if (!_urlWebApi.EndsWith("/"))
                        _urlWebApi += "/";
            }
        }

        public int? TimeoutSec { get; set; }

        public WebApiCaller(string configWebApiUrl, SecurityProtocolType securityProtocolType)
        {
            ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol | securityProtocolType;
            UrlWebApi = ConfigurationManager.AppSettings.Get(configWebApiUrl);
            TimeoutSec = ConfigurationManager.AppSettings.Get("WebApiCallerTimeOutSec").ToIntNull();
        }

        public WebApiCaller(string configWebApiUrl)
        {
            ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | (SecurityProtocolType)768 | (SecurityProtocolType)3072;
            UrlWebApi = ConfigurationManager.AppSettings.Get(configWebApiUrl);
            TimeoutSec = ConfigurationManager.AppSettings.Get("WebApiCallerTimeOutSec").ToIntNull();
        }

        public WebApiCaller(enWebApiUrlType webApiUrlType)
        {
            ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | (SecurityProtocolType)768 | (SecurityProtocolType)3072;
            string configWebApiUrl = string.Format("UrlWebApi_{0}", webApiUrlType.ToString());

            UrlWebApi = ConfigurationManager.AppSettings.Get(configWebApiUrl);
            TimeoutSec = ConfigurationManager.AppSettings.Get("WebApiCallerTimeOutSec").ToIntNull();
        }

        /// <summary>
        /// Authenticate
        /// </summary>
        /// <param name="apiRequest">Specify ClientIP, AppName, SessionID, Body</param>
        /// <returns>ApiResponse of AuthResult</returns>
        public ApiResponse<AuthResult> Authenticate(ApiRequest<UserAuthData> apiRequest)
        {
            var apiResponse = new ApiResponse<AuthResult>();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);

                if (apiRequest.Body != null)
                    apiRequest.AuthToken = apiRequest.Body.GetUserAuthSsoToken(null).FormatSsoToken();
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetRequestUri("Auth", "PostAuthorize");

                try
                {
                    var responseCall = client.PostAsJsonAsync(requestUri, apiRequest.Body);
                    var response= responseCall.Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse<AuthResult>>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }

                return apiResponse;
            }
        }

        /// <summary>
        /// Authenticate from Token
        /// </summary>
        /// <param name="apiRequest">Specify ClientIP, AppName, SessionID, Body</param>
        /// <returns>ApiResponse of AuthResult</returns>
        public ApiResponse<AuthResult> AuthenticateFromToken(ApiRequest<UserAuthSsoToken> apiRequest)
        {
            var apiResponse = new ApiResponse<AuthResult>();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);

                if (apiRequest.Body != null)
                    apiRequest.AuthToken = apiRequest.Body.FormatSsoToken();
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetRequestUri("Auth", "PostAuthorizeFromToken");

                try
                {
                    var response = client.PostAsJsonAsync(requestUri, apiRequest.Body).Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse<AuthResult>>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }

                return apiResponse;
            }
        }

        /// <summary>
        /// Authenticate from Token
        /// </summary>
        /// <param name="apiRequest">Specify ClientIP, AppName, SessionID, Body</param>
        /// <returns>ApiResponse of AuthResult</returns>
        public ApiResponse<AuthResult> AuthenticateFromToken(ApiRequest<string> apiRequest)
        {
            var apiResponse = new ApiResponse<AuthResult>();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);

                if (apiRequest.Body != null)
                    apiRequest.AuthToken = apiRequest.Body;
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetRequestUri("Auth", "PostAuthorizeFromTokenString");

                try
                {
                    var response = client.PostAsJsonAsync(requestUri, apiRequest.Body).Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse<AuthResult>>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }

                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with GET method using out parameter
        /// </summary>
        /// <typeparam name="Tin">input type</typeparam>
        /// <typeparam name="Tout">output type</typeparam>
        /// <param name="apiRequest">input object</param>
        /// <param name="controller">controller name</param>
        /// <param name="action">action name</param>
        /// <param name="queryStrings">query string parameters</param>
        /// <returns>ApiResponse<Tout></returns>
        public ApiResponse<Tout> CallWebApiGet<Tout>(ApiRequest apiRequest, string controller, string action, params string[] queryStrings)
        {
            var apiResponse = new ApiResponse<Tout>();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetRequestUri(controller, action, queryStrings);

                try
                {
                    var response = client.GetAsync(requestUri).Result;
                    response.EnsureSuccessStatusCode();
                    //var test = response.Content.ReadAsStringAsync().Result;
                    apiResponse = response.Content.ReadAsAsync<ApiResponse<Tout>>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }
                
                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with GET method using out parameter
        /// </summary>
        /// <typeparam name="Tin">input type</typeparam>
        /// <typeparam name="Tout">output type</typeparam>
        /// <param name="apiRequest">input object</param>
        /// <param name="controller">controller name</param>
        /// <param name="action">action name</param>
        /// <param name="id">object id</param>
        /// <returns>ApiResponse<Tout></returns>
        public ApiResponse<Tout> CallWebApiGetById<Tout>(ApiRequest apiRequest, string controller, string action, int id)
        {
            return CallWebApiGet<Tout>(apiRequest, controller, action, string.Format("id={0}", id));
        }

        /// <summary>
        /// Call Webapi with POST method using out parameter
        /// </summary>
        /// <typeparam name="Tin">input type</typeparam>
        /// <typeparam name="Tout">output type</typeparam>
        /// <param name="apiRequest">input object</param>
        /// <param name="controller">controller name</param>
        /// <param name="action">action name</param>
        /// <param name="queryStrings">query string parameters</param>
        /// <returns>ApiResponse<Tout></returns>
        public ApiResponse<Tout> CallWebApiPost<Tin, Tout>(ApiRequest<Tin> apiRequest, string controller, string action, string queryStrings = null)
        {
            var apiResponse = new ApiResponse<Tout>();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetRequestUri(controller, action, queryStrings);

                try
                {
                    var response = client.PostAsJsonAsync(requestUri, apiRequest.Body).Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse<Tout>>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }

                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with POST method
        /// </summary>
        /// <typeparam name="Tin">input type</typeparam>
        /// <param name="apiRequest">input object</param>
        /// <param name="controller">controller name</param>
        /// <param name="action">action name</param>
        /// <param name="queryStrings">query string parameters</param>
        /// <returns>ApiResponse</returns>
        public ApiResponse CallVoidWebApiPost<Tin>(ApiRequest<Tin> apiRequest, string controller, string action, string queryStrings = null)
        {
            var apiResponse = new ApiResponse();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetRequestUri(controller, action, queryStrings);

                try
                {
                    var response = client.PostAsJsonAsync(requestUri, apiRequest.Body).Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }

                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with PUT method using out parameter
        /// </summary>
        /// <typeparam name="Tin">input type</typeparam>
        /// <typeparam name="Tout">output type</typeparam>
        /// <param name="apiRequest">input object</param>
        /// <param name="controller">controller name</param>
        /// <param name="action">action name</param>
        /// <param name="queryStrings">query string parameters</param>
        /// <returns>ApiResponse of Tout</returns>
        public ApiResponse<Tout> CallWebApiPut<Tin, Tout>(ApiRequest<Tin> apiRequest, string controller, string action, params string[] queryStrings)
        {
            var apiResponse = new ApiResponse<Tout>();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetRequestUri(controller, action, queryStrings);

                try
                {
                    var response = client.PutAsJsonAsync(requestUri, apiRequest.Body).Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse<Tout>>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }
                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with PUT method using out parameter
        /// </summary>
        /// <typeparam name="Tin">input type</typeparam>
        /// <param name="apiRequest">input object</param>
        /// <param name="controller">controller name</param>
        /// <param name="action">action name</param>
        /// <param name="queryStrings">query string parameters</param>
        /// <returns>ApiResponse</returns>
        public ApiResponse CallVoidWebApiPut<Tin>(ApiRequest<Tin> apiRequest, string controller, string action, params string[] queryStrings)
        {
            var apiResponse = new ApiResponse();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetRequestUri(controller, action, queryStrings);

                try
                {
                    var response = client.PutAsJsonAsync(requestUri, apiRequest.Body).Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }
                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with DELETE method using out parameter
        /// </summary>
        /// <typeparam name="Tin">input type</typeparam>
        /// <typeparam name="Tout">output type</typeparam>
        /// <param name="apiRequest">input object</param>
        /// <param name="controller">controller name</param>
        /// <param name="action">action name</param>
        /// <param name="queryStrings">query string parameters</param>
        /// <returns>ApiResponse of Tout</returns>
        public ApiResponse<Tout> CallWebApiDelete<Tin, Tout>(ApiRequest<Tin> apiRequest, string controller, string action, params string[] queryStrings)
        {
            var apiResponse = new ApiResponse<Tout>();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetRequestUri(controller, action, queryStrings);

                try
                {
                    var response = client.DeleteAsync(requestUri).Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse<Tout>>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }
                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with DELETE method without out parameter
        /// </summary>
        /// <typeparam name="Tin">input type</typeparam>
        /// <param name="apiRequest">input object</param>
        /// <param name="controller">controller name</param>
        /// <param name="action">action name</param>
        /// <param name="queryStrings">query string parameters</param>
        /// <returns>ApiResponse</returns>
        public ApiResponse CallVoidWebApiDelete<Tin>(ApiRequest<Tin> apiRequest, string controller, string action, params string[] queryStrings)
        {
            var apiResponse = new ApiResponse();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetRequestUri(controller, action, queryStrings);

                try
                {
                    var response = client.DeleteAsync(requestUri).Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }
                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with GET method, encoded parameters and out parameter
        /// </summary>
        /// <typeparam name="Tout">output type</typeparam>
        /// <param name="apiRequest">input object</param>
        /// <param name="controller">controller name</param>
        /// <param name="action">action name</param>
        /// <param name="queryParameters">query string parameters</param>
        /// <returns>ApiResponse of Tout</returns>
        public ApiResponse<Tout> CallEncodedWebApiGet<Tout>(ApiRequest apiRequest, string controller, string action, params QueryParameter[] queryParameters)
        {
            var apiResponse = new ApiResponse<Tout>();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetEncodedRequestUri(controller, action, queryParameters);

                try
                {
                    var response =  client.GetAsync(requestUri).Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse<Tout>>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                    
                }
                return apiResponse;
            }
        }

        

        /// <summary>
        /// Call Webapi with POST method, encoded parameters and out parameter
        /// </summary>
        /// <typeparam name="Tin">input type</typeparam>
        /// <typeparam name="Tout">output type</typeparam>
        /// <param name="apiRequest">input object</param>
        /// <param name="controller">controller name</param>
        /// <param name="action">action name</param>
        /// <param name="queryParameters">query string parameters</param>
        /// <returns>ApiResponse of Tout</returns>
        public ApiResponse<Tout> CallEncodedWebApiPost<Tin, Tout>(ApiRequest<Tin> apiRequest, string controller, string action, params QueryParameter[] queryParameters)
        {
            var apiResponse = new ApiResponse<Tout>();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetEncodedRequestUri(controller, action, queryParameters);

                try
                {
                    var response = client.PostAsJsonAsync(requestUri, apiRequest.Body).Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse<Tout>>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }

                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with POST method and encoded parameters, without out parameter
        /// </summary>
        /// <typeparam name="Tin"></typeparam>
        /// <param name="apiRequest"></param>
        /// <param name="controller"></param>
        /// <param name="action"></param>
        /// <param name="queryParameters"></param>
        /// <returns>ApiResponse</returns>
        public ApiResponse CallVoidEncodedWebApiPost<Tin>(ApiRequest<Tin> apiRequest, string controller, string action, params QueryParameter[] queryParameters)
        {
            var apiResponse = new ApiResponse();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetEncodedRequestUri(controller, action, queryParameters);

                try
                {
                    var response = client.PostAsJsonAsync(requestUri, apiRequest.Body).Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }

                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with PUT method, encoded parameters and out parameter
        /// </summary>
        /// <typeparam name="Tin">input type</typeparam>
        /// <typeparam name="Tout">output type</typeparam>
        /// <param name="apiRequest">input object</param>
        /// <param name="controller">controller name</param>
        /// <param name="action">action name</param>
        /// <param name="queryParameters">query string parameters</param>
        /// <returns>ApiResponse of Tout</returns>
        public ApiResponse<Tout> CallEncodedWebApiPut<Tin, Tout>(ApiRequest<Tin> apiRequest, string controller, string action, params QueryParameter[] queryParameters)
        {
            var apiResponse = new ApiResponse<Tout>();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetEncodedRequestUri(controller, action, queryParameters);

                try
                {
                    var response = client.PutAsJsonAsync(requestUri, apiRequest.Body).Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse<Tout>>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }
                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with PUT method, encoded parameters without out parameter
        /// </summary>
        /// <typeparam name="Tin">input type</typeparam>
        /// <param name="apiRequest">input object</param>
        /// <param name="controller">controller name</param>
        /// <param name="action">action name</param>
        /// <param name="queryParameters">query string parameters</param>
        /// <returns>ApiResponse</returns>
        public ApiResponse CallVoidEncodedWebApiPut<Tin>(ApiRequest<Tin> apiRequest, string controller, string action, params QueryParameter[] queryParameters)
        {
            var apiResponse = new ApiResponse();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetEncodedRequestUri(controller, action, queryParameters);

                try
                {
                    var response = client.PutAsJsonAsync(requestUri, apiRequest.Body).Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }
                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with DELETE method, encoded parameters and out parameter
        /// </summary>
        /// <typeparam name="Tin">input type</typeparam>
        /// <typeparam name="Tout">output type</typeparam>
        /// <param name="apiRequest">input object</param>
        /// <param name="controller">controller name</param>
        /// <param name="action">action name</param>
        /// <param name="queryParameters">query string parameters</param>
        /// <returns>ApiResponse of Tout</returns>
        public ApiResponse<Tout> CallEncodedWebApiDelete<Tin, Tout>(ApiRequest<Tin> apiRequest, string controller, string action, params QueryParameter[] queryParameters)
        {
            var apiResponse = new ApiResponse<Tout>();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetEncodedRequestUri(controller, action, queryParameters);

                try
                {
                    var response = client.DeleteAsync(requestUri).Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse<Tout>>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }
                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with DELETE method, encoded parameters without out parameter
        /// </summary>
        /// <typeparam name="Tin">input type</typeparam>
        /// <param name="apiRequest">input object</param>
        /// <param name="controller">controller name</param>
        /// <param name="action">action name</param>
        /// <param name="queryParameters">query string parameters</param>
        /// <returns>ApiResponse</returns>
        public ApiResponse CallVoidEncodedWebApiDelete<Tin>(ApiRequest<Tin> apiRequest, string controller, string action, params QueryParameter[] queryParameters)
        {
            var apiResponse = new ApiResponse();

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                apiRequest.SetToHttpRequestHeaders(client.DefaultRequestHeaders);
                var requestUri = GetEncodedRequestUri(controller, action, queryParameters);

                try
                {
                    var response = client.DeleteAsync(requestUri).Result;
                    response.EnsureSuccessStatusCode();
                    apiResponse = response.Content.ReadAsAsync<ApiResponse>().Result;
                }
                catch (Exception ex)
                {
                    apiResponse.Success = false;
                    apiResponse.SetMessageCode(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT);
                    apiResponse.ExceptionMessage = ex.ToString();
                }
                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with POST method with encoded parameters using form data
        /// </summary>
        /// <typeparam name="Tout">output type</typeparam>
        /// <param name="apiRequest">input object</param>
        /// <param name="controller">controller name</param>
        /// <param name="action">action name</param>
        /// <param name="files">list of file data</param>
        /// <param name="formFields">key/value pairs of form fields</param>
        /// <param name="queryParameters">query string parameters</param>
        /// <returns>ApiResponse of Tout</returns>
        public ApiResponse<Tout> CallEncodedWebApiPostFormData<Tout>(ApiRequest apiRequest, string controller, string action, List<FileData> files, NameValueCollection formFields = null, params QueryParameter[] queryParameters)
        {
            string boundary = string.Format("----WebKitFormBoundary{0:N}", Guid.NewGuid());

            var requestUri = new Uri(new Uri(UrlWebApi), GetEncodedRequestUri(controller, action, queryParameters));

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(requestUri);
            if (TimeoutSec.HasValue)
                request.Timeout = TimeoutSec.Value * 1000;

            request.Headers.Add("Authorization", "Basic " + apiRequest.AuthToken);
            request.Headers.Add("X-ClientIP", apiRequest.ClientIP);
            request.Headers.Add("X-AppName", apiRequest.AppName);
            request.Headers.Add("X-SessionID", apiRequest.SessionID);

            request.ContentType = "multipart/form-data; boundary=" + boundary;
            request.Method = "POST";
            //request.KeepAlive = true;

            try
            {
                using (var memStream = new MemoryStream())
                {
                    var boundarybytes = Encoding.UTF8.GetBytes("\r\n--" + boundary + "\r\n");
                    var endBoundaryBytes = Encoding.UTF8.GetBytes("\r\n--" + boundary + "--\r\n");


                    string formdataTemplate = "\r\n--" + boundary + "\r\nContent-Disposition: form-data; name=\"{0}\";\r\n\r\n{1}";

                    if (formFields != null)
                    {
                        foreach (string key in formFields.Keys)
                        {
                            string formitem = string.Format(formdataTemplate, key, formFields[key]);
                            byte[] formitembytes = Encoding.UTF8.GetBytes(formitem);
                            memStream.Write(formitembytes, 0, formitembytes.Length);
                        }
                    }

                    var headerTemplate =
                        "Content-Disposition: form-data; name=\"{0}\"; filename=\"{1}\"\r\n" +
                        "Content-Type: {2}\r\n\r\n";

                    foreach (var file in files)
                    {
                        memStream.Write(boundarybytes, 0, boundarybytes.Length);
                        var header = string.Format(headerTemplate, file.DataName, file.FileName, MimeMapping.GetMimeMapping(file.FileName));
                        var headerbytes = Encoding.UTF8.GetBytes(header);

                        memStream.Write(headerbytes, 0, headerbytes.Length);
                        memStream.Write(file.Content, 0, file.Content.Length);
                    }

                    memStream.Write(endBoundaryBytes, 0, endBoundaryBytes.Length);
                    request.ContentLength = memStream.Length;

                    using (var requestStream = request.GetRequestStream())
                    {
                        memStream.Position = 0;
                        byte[] tempBuffer = new byte[memStream.Length];
                        memStream.Read(tempBuffer, 0, tempBuffer.Length);
                        memStream.Close();
                        requestStream.Write(tempBuffer, 0, tempBuffer.Length);
                    }

                    using (var response = request.GetResponse())
                    {
                        var responseStream = response.GetResponseStream();
                        var responseReader = new StreamReader(responseStream);
                        var responseString = responseReader.ReadToEnd();
                        return JsonSerializer.StringToObject<ApiResponse<Tout>>(responseString);
                    }
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<Tout>(MessageCodesSystem.ERR_SYS_WEBAPI_CLIENT)
                {
                    Success = false,
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        /// <summary>
        /// Call Webapi with GET method, encoded parameters and out parameter
        /// </summary>
        /// <typeparam name="Tout">Response type</typeparam>
        /// <param name="requestUri">Request uri</param>
        /// <param name="queryParameters">Query string parameters</param>
        /// <param name="headers">Request custom headers</param>
        /// <param name="authentication">Request authentication header</param>
        /// <returns>Response of Tout</returns>
        public Tout CallGenericWebApiGet<Tout>(string requestUri, QueryParameter[] queryParameters = null, Dictionary<string, string> headers = null, AuthenticationHeader authentication = null)
        {
            Tout apiResponse;

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                Utilities.SetHttpRequestHeaders(client.DefaultRequestHeaders, headers, authentication);
                var uri = GetEncodedRequestUri(requestUri, queryParameters);

                var response = client.GetAsync(uri).Result;
                response.EnsureSuccessStatusCode();
                apiResponse = response.Content.ReadAsAsync<Tout>().Result;

                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with POST method, encoded parameters and out parameter
        /// </summary>
        /// <typeparam name="Tin">Request body type</typeparam>
        /// <typeparam name="Tout">Response type</typeparam>
        /// <param name="value">Request body</param>
        /// <param name="requestUri">Request uri</param>
        /// <param name="queryParameters">Query string parameters</param>
        /// <param name="headers">Request custom headers</param>
        /// <param name="authentication">Request authentication header</param>
        /// <returns>Response of Tout</returns>
        public Tout CallGenericWebApiPost<Tin, Tout>(Tin value, string requestUri, QueryParameter[] queryParameters = null, Dictionary<string, string> headers = null, AuthenticationHeader authentication = null)
        {
            Tout apiResponse;

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                Utilities.SetHttpRequestHeaders(client.DefaultRequestHeaders, headers, authentication);
                var uri = GetEncodedRequestUri(requestUri, queryParameters);

                var response = client.PostAsJsonAsync(uri, value).Result;
                response.EnsureSuccessStatusCode();
                apiResponse = response.Content.ReadAsAsync<Tout>().Result;

                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with PUT method, encoded parameters and out parameter
        /// </summary>
        /// <typeparam name="Tin">Request body type</typeparam>
        /// <typeparam name="Tout">Response type</typeparam>
        /// <param name="value">Request body</param>
        /// <param name="requestUri">Request uri</param>
        /// <param name="queryParameters">Query string parameters</param>
        /// <param name="headers">Request custom headers</param>
        /// <param name="authentication">Request authentication header</param>
        /// <returns>Response of Tout</returns>
        public Tout CallGenericWebApiPut<Tin, Tout>(Tin value, string requestUri, QueryParameter[] queryParameters = null, Dictionary<string, string> headers = null, AuthenticationHeader authentication = null)
        {
            Tout apiResponse;

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                Utilities.SetHttpRequestHeaders(client.DefaultRequestHeaders, headers, authentication);
                var uri = GetEncodedRequestUri(requestUri, queryParameters);

                var response = client.PutAsJsonAsync(uri, value).Result;
                response.EnsureSuccessStatusCode();
                apiResponse = response.Content.ReadAsAsync<Tout>().Result;

                return apiResponse;
            }
        }

        /// <summary>
        /// Call Webapi with DELETE method, encoded parameters and out parameter
        /// </summary>
        /// <typeparam name="Tout">Response type</typeparam>
        /// <param name="requestUri">Request uri</param>
        /// <param name="queryParameters">Query string parameters</param>
        /// <param name="headers">Request custom headers</param>
        /// <param name="authentication">Request authentication header</param>
        /// <returns>Response of Tout</returns>
        public Tout CallGenericWebApiDelete<Tout>(string requestUri, QueryParameter[] queryParameters = null, Dictionary<string, string> headers = null, AuthenticationHeader authentication = null)
        {
            Tout apiResponse;

            using (var client = new HttpClient())
            {
                if (TimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(TimeoutSec.Value);

                client.BaseAddress = new Uri(UrlWebApi);
                Utilities.SetHttpRequestHeaders(client.DefaultRequestHeaders, headers, authentication);
                var uri = GetEncodedRequestUri(requestUri, queryParameters);

                var response = client.DeleteAsync(uri).Result;
                response.EnsureSuccessStatusCode();
                apiResponse = response.Content.ReadAsAsync<Tout>().Result;

                return apiResponse;
            }
        }

        public static string GetRequestUri(string controller, string action, params string[] queryStrings)
        {
            var requestUri = string.Format("api/{0}/{1}", controller, action);

            string queryString = "";
            foreach (var q in queryStrings)
            {
                if (string.IsNullOrEmpty(queryString))
                    queryString += "?";
                else
                    queryString += "&";
                queryString += q;
            }
            return requestUri += queryString;
        }

        public static string GetEncodedRequestUri(string controller, string action, params QueryParameter[] queryParameters)
        {
            var requestUri = string.Format("api/{0}/{1}", controller, action);
            return requestUri += GetEncodedQueryString(queryParameters);
        }

        public static string GetEncodedRequestUri(string requestUri, params QueryParameter[] queryParameters)
        {
            return requestUri += GetEncodedQueryString(queryParameters);
        }

        private static string GetEncodedQueryString(params QueryParameter[] queryParameters)
        {
            string queryString = "";

            if (queryParameters == null)
                return queryString;

            foreach (var q in queryParameters)
            {
                if (string.IsNullOrEmpty(queryString))
                    queryString += "?";
                else
                    queryString += "&";
                queryString += q.ToString();
            }
            return queryString;
        }

        public static void SetApiRequestBodyFromJson<T>(ApiRequest<T> apiRequest, string json)
        {
            apiRequest.Body = JsonSerializer.StringToObject<T>(json);
        }
    }
}
