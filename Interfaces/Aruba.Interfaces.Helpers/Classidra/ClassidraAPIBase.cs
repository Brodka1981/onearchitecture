using Aruba.Interfaces.Helpers.Classidra.ResponseModels;
using Aruba.Interfaces.Helpers.KeyCloak;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Aruba.Interfaces.Helpers.Classidra
{
    public class ClassidraAPIBase
    {
        private string _token;
        private string _baseUrl;
        private KeyCloakInterface _keyCloak = null;

        /// <summary>
        /// Initialize the class with credential taken from web.config
        /// </summary>
        /// <param name="configPrefixKey">The prefix key of web.config. if "foo.bar" is passed, the API will read the key starting with "Classidra.foo.bar.KeyCloak" from web.config</param>
        protected ClassidraAPIBase(string configPrefixKey, string baseUrl = "") 
        {
            _baseUrl = baseUrl;

            if (string.IsNullOrEmpty(_baseUrl))
            {
                _baseUrl = ConfigurationManager.AppSettings[$"Classidra.ApiBaseUrl"];
                if (string.IsNullOrEmpty(_baseUrl))
                {
                    throw new Exception(ClassidraAPIMessageCodes.ERR_CLAAPI_NO_BASEURL.Message);
                }
            }

            //configuring keyCloack
            string keyCloakBaseUrl = ConfigurationManager.AppSettings[$"Classidra.{configPrefixKey}.KeyCloak.ApiBaseUrl"];
            string keyCloakclientId = ConfigurationManager.AppSettings[$"Classidra.{configPrefixKey}.KeyCloak.ClientId"];
            string keyCloakClientSecret = ConfigurationManager.AppSettings[$"Classidra.{configPrefixKey}.KeyCloak.ClientSecret"];

            if (!string.IsNullOrEmpty(keyCloakBaseUrl) && !string.IsNullOrEmpty(keyCloakclientId) && !string.IsNullOrEmpty(keyCloakClientSecret))
            {
                keyCloakBaseUrl = keyCloakBaseUrl.Trim();
                _keyCloak = new KeyCloakInterface(keyCloakBaseUrl, keyCloakclientId, keyCloakClientSecret);
            }
            else
            {
                throw new Exception(ClassidraAPIMessageCodes.ERR_CLAAPI_NO_KEYCLOACK_ENDPOINT.Message);
            }

        }

        protected string GetToken()
        {
            string result = string.Empty;
            result = _keyCloak.GetAccessToken();
            return result;
        }


        protected ClassidraAPIResponse CallAPI<TIn>(HttpMethod method, string path, TIn httpBody, List<RequestModels.ClassidraAPICustomHeader> customHeaders)
        {
            ClassidraAPIResponse result = new ClassidraAPIResponse();
            string strResult = string.Empty;
            Guid requestGuid = Guid.NewGuid();
            result.APITransactionID = requestGuid;

            HttpClient _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(_baseUrl);

            //adding request guid:
            _httpClient.DefaultRequestHeaders.Add("IDProcessTX", $"{requestGuid}");

            if(customHeaders != null && customHeaders.Any())
            {
                customHeaders.ForEach(x =>
                {
                    _httpClient.DefaultRequestHeaders.Add(x.HeaderName, x.Value);
                });
            }


            using (var request = new HttpRequestMessage(method, path))
            {
                _token = GetToken();

                if (!string.IsNullOrEmpty(_token))
                {
                    _token = _token.Trim();
                    _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_token}");
                }
                else
                {
                    throw new Exception(ClassidraAPIMessageCodes.ERR_CLAAPI_NO_TOKEN.Message);
                }


                string strHttpBody = "";
                
                if(typeof(TIn) == typeof(string))
                {
                    strHttpBody = httpBody.ToString();
                }
                else
                {
                   strHttpBody = JsonConvert.SerializeObject(httpBody);
                }

                if (!string.IsNullOrEmpty(strHttpBody))
                {
                    result.RequestBody = strHttpBody;
                    request.Content = new StringContent(strHttpBody, Encoding.UTF8, "application/json");
                }

                try
                {
                    var response = _httpClient.SendAsync(request).Result;

                    if (response.StatusCode == HttpStatusCode.OK ||
                        response.StatusCode == HttpStatusCode.Accepted ||
                        response.StatusCode == HttpStatusCode.Created)
                    {
                        strResult = response.Content.ReadAsStringAsync().Result;
                        result.Success = true;
                        result.StatusCode = response.StatusCode;
                        result.ResultMessage = strResult;
                    }
                    else
                    {
                        strResult = response.Content.ReadAsStringAsync().Result;
                        result.Success = false;
                        result.StatusCode = response.StatusCode;
                        result.ErrorMessage = strResult;
                    }
                }
                catch (HttpRequestException ex)
                {
                    strResult = ex.Message;
                    result.Success = false;
                    result.StatusCode = null;
                    result.ErrorMessage = strResult;
                }
                catch (Exception ex)
                {
                    strResult = ex.Message;
                    result.Success = false;
                    result.StatusCode = null;
                    result.ErrorMessage = strResult;
                }

            }

            return result;
        }

        internal ClassidraAPIResponse CallApiGet(string path, List<RequestModels.ClassidraAPICustomHeader> customHeaders)
        {
            var result = CallAPI(HttpMethod.Get, path, string.Empty, customHeaders);

            return result;
        }

        internal ClassidraAPIResponse CallApiPost<TIn>(string path, TIn httpBody, List<RequestModels.ClassidraAPICustomHeader> customHeaders)
        {
            var result = CallAPI(HttpMethod.Post, path, httpBody, customHeaders);

            return result;
        }

        internal ClassidraAPIResponse CallApiPut<TIn>(string path, TIn httpBody, List<RequestModels.ClassidraAPICustomHeader> customHeaders)
        {
            var result = CallAPI(HttpMethod.Put, path, httpBody, customHeaders);

            return result;
        }

        internal ClassidraAPIResponse CallApiDelete(string path, string httpBody, List<RequestModels.ClassidraAPICustomHeader> customHeaders)
        {
            var result = CallAPI(HttpMethod.Delete, path, httpBody, customHeaders);
            return result;
        }


        internal ClassidraResponse<TOut> CallApiGet<TOut>(string path, List<RequestModels.ClassidraAPICustomHeader> customHeaders)
        {
            var apiResult = CallAPI(HttpMethod.Get, path, string.Empty, customHeaders);
            ClassidraResponse<TOut> result = EvaluateAPIResult<TOut>(apiResult);

            return result;
        }

        internal ClassidraResponse<TOut> CallApiPost<TIn, TOut>(string path, TIn httpBody, List<RequestModels.ClassidraAPICustomHeader> customHeaders)
        {
            var apiResult = CallAPI(HttpMethod.Post, path, httpBody, customHeaders);
            ClassidraResponse<TOut> result = EvaluateAPIResult<TOut>(apiResult);

            return result;
        }

        internal ClassidraResponse<TOut> CallApiPut<TIn, TOut>(string path, TIn httpBody, List<RequestModels.ClassidraAPICustomHeader> customHeaders)
        {
            var apiResult = CallAPI(HttpMethod.Put, path, httpBody, customHeaders);
            ClassidraResponse<TOut> result = EvaluateAPIResult<TOut>(apiResult);

            return result;
        }

        internal ClassidraResponse<TOut> CallApiDelete<TOut>(string path, List<RequestModels.ClassidraAPICustomHeader> customHeaders)
        {
            var apiResult = CallAPI(HttpMethod.Delete, path, string.Empty, customHeaders);
            ClassidraResponse<TOut> result = EvaluateAPIResult<TOut>(apiResult);

            return result;
        }

        private ClassidraResponse<T> EvaluateAPIResult<T>(ClassidraAPIResponse response)
        {
            var result = new ClassidraResponse<T>(response);
            T objResult = default(T);
            List<HttpStatusCode> successCodes = new List<HttpStatusCode>() { HttpStatusCode.OK, HttpStatusCode.Accepted, HttpStatusCode.Created };

            if(response != null && response.Success) 
            {
                //Response is good, I try to deserialize the object:
                if(typeof(T) == typeof(string) ||
                    typeof(T) == typeof(int) ||
                    typeof(T) == typeof(decimal) ||
                    typeof(T) == typeof(bool))
                {
                    objResult = (T)Convert.ChangeType(response.ResultMessage, typeof(T));
                }
                else
                {
                    objResult = JsonConvert.DeserializeObject<T>(response.ResultMessage);
                }
            }
            else
            {
                objResult = default (T);
            }

            result.ResponseData = objResult;
            return result;
        }

    }
}
