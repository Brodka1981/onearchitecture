using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;

namespace Aruba.Interfaces.Helpers.C4C
{
    public class ApiClient
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["C4C.ApiUrl"];
        private static readonly string OAuthApiUrl = ConfigurationManager.AppSettings["C4C.OAuthApiUrl"];
        private static readonly string ClientId = ConfigurationManager.AppSettings["C4C.ClientId"];
        private static readonly string ClientSecret = ConfigurationManager.AppSettings["C4C.ClientSecret"];
        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["C4C.RequestTimeoutSec"].ToIntNull();
        private readonly RestPayloadSerializer payloadSerializer = new RestPayloadSerializer();

        private TokenResponse AccessToken { get; set; }
        
        public ApiResult<List<C4CFlexibleDocument>> GetDocuments(params string[] indexList)
        {
            var indexes = string.Join(",", indexList);
            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/aruba-docservice/pdfServlet?indici={indexes}");

            ApiResult<List<C4CFlexibleDocument>> result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool? isValidDataResult = null;
                    string faultMessage = null;

                    ParsedResponse<List<C4CFlexibleDocument>> apiResult = ParseResponse(response.Content, ParseDocumentList);

                    if (response.IsSuccessStatusCode)
                    {
                        isValidDataResult = apiResult.Data != null;
                    }
                    else if (!string.IsNullOrWhiteSpace(apiResult.ErrorMessage))
                    {
                        faultMessage = $"{apiResult.ErrorMessage}";
                    }

                    result = new ApiResult<List<C4CFlexibleDocument>>
                    {
                        IsSuccess = response.IsSuccessStatusCode,
                        IsValidDataResult = isValidDataResult,
                        FaultMessage = faultMessage,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request),
                        ResponsePayload = payloadSerializer.SerializeResponse(response, apiResult.RawContent),
                        ResponseContent = apiResult.RawContent,
                        ResultData = apiResult.Data
                    };
                }
            }

            return result;
        }

        public ApiResult<byte[]> GetDocument(string fileName, string objectId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/aruba-docservice/downloadPdf?fileName={fileName}&objectId={objectId}");

            ApiResult<byte[]> result;
            using (request)
            {
                HttpResponseMessage response = SendRequest(request);
                using (response)
                {
                    bool? isValidDataResult = null;                    

                    byte[] byteArray = null;
                    try
                    {
                        byteArray = response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
                    }
                    catch
                    {                        
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        isValidDataResult = byteArray != null;
                    }                    

                    result = new ApiResult<byte[]>
                    {
                        IsSuccess = response.IsSuccessStatusCode && byteArray != null,
                        IsValidDataResult = isValidDataResult,
                        ResponseStatus = response.StatusCode,
                        RequestPayload = payloadSerializer.SerializeRequest(request),
                        ResultData = byteArray
                    };
                }
            }

            return result;
        }

        private HttpResponseMessage SendRequest(HttpRequestMessage request)
        {
            if (!ServicePointManager.SecurityProtocol.HasFlag(SecurityProtocolType.Tls12))
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            }

            HttpResponseMessage response;

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (RequestTimeoutSec.HasValue)
                {
                    client.Timeout = TimeSpan.FromSeconds(RequestTimeoutSec.Value);
                }
                
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", GetAccessToken());
                
                try
                {
                    response = client.SendAsync(request).GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesC4C.ERR_C4C_APIREQUESTFAILURE, ex);
                }
            }

            return response;
        }


        private string GetAccessToken()
        {
            string accessToken = AccessToken?.GetValidAccessToken();
            if (string.IsNullOrEmpty(accessToken))
                accessToken = RequestAccessToken();

            if (string.IsNullOrEmpty(accessToken))
                throw new WorkflowOperationException(MessageCodesC4C.ERR_C4C_GETACCESSTOKEN_APIREQUESTFAILURE);
            

            return accessToken;
        }

        private string RequestAccessToken()
        {            
            string content = string.Format("grant_type=client_credentials");
            var request = new HttpRequestMessage()
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(OAuthApiUrl),
                Content = new StringContent(content),
            };
            var authenticationString = $"{ClientId}:{ClientSecret}";
            var base64EncodedAuthenticationString = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(authenticationString));
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", base64EncodedAuthenticationString);
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");

            HttpResponseMessage response;
            using (var client = new HttpClient())
            {
                if (RequestTimeoutSec.HasValue)
                    client.Timeout = TimeSpan.FromSeconds(RequestTimeoutSec.Value);
                
                try
                {
                    response = client.SendAsync(request).GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesC4C.ERR_C4C_GETACCESSTOKEN_APIREQUESTFAILURE.AddPar(ex.Message), ex);
                }
            }

            string result = string.Empty;
            try
            {
                result = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                TokenResponse token = JsonConvert.DeserializeObject<TokenResponse>(result);
                if (!token.IsValid)
                    throw new WorkflowOperationException(MessageCodesC4C.ERR_C4C_GETACCESSTOKEN_APIREQUESTFAILURE.AddPar(token.Error));
                return token.AccessToken;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesC4C.ERR_C4C_GETACCESSTOKEN_APIREQUESTFAILURE.AddPar(result + " ERROR: " + ex.Message));                
            }
        }
        
        private List<C4CFlexibleDocument> ParseDocumentList(string content)
        {           
            if (string.IsNullOrEmpty(content))
                return null;

            List<C4CFlexibleDocument> result = new List<C4CFlexibleDocument>();
            var lines = content.Split(new char[] { '|' }, StringSplitOptions.None); 
            foreach (var ln in lines)
            {
                var docLn = ln.Split(':');
                C4CFlexibleDocument document = new C4CFlexibleDocument
                {
                    FileName = docLn[0],
                    Code = docLn[1],
                    Key = docLn[2],
                    DateTime = DateTime.ParseExact(docLn[3], "yyyy-MM-dd HH-mm-ss.fff", System.Globalization.CultureInfo.InvariantCulture)
                };
                result.Add(document);
            }
            return result;
        }

        private ParsedResponse<TData> ParseResponse<TData>(HttpContent content, Func<string, TData> dataParser)
        {
            string responseContent;
            
            try
            {
                responseContent = content.ReadAsStringAsync().GetAwaiter().GetResult();
            }
            catch
            {
                responseContent = null;
            }

            TData parsedData = default(TData);
            try
            {
                parsedData = dataParser(responseContent);
            }
            catch
            {
                // wrong data format
            }

            return new ParsedResponse<TData>
            {
                RawContent = responseContent,
                Data = parsedData
            };
        }                

        private class ParsedResponse<TData>
        {
            public string RawContent { get; set; }
            public TData Data { get; set; }            
            public string ErrorMessage { get; set; }
        }
    }    
}
