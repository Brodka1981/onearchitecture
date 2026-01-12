using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Aruba.Interfaces.DnsProvider
{
    public class ApiClient
    {
        private static readonly string ApiUrl = ConfigurationManager.AppSettings["DNS.ProviderApi.ApiUrl"];
        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["DNS.ProviderApi.RequestTimeoutSec"].ToIntNull();
        private static readonly string KeycloakApiUrl = ConfigurationManager.AppSettings["DNS.Keycloak.ApiUrl"];
        private static readonly string KeycloakClientId = ConfigurationManager.AppSettings["DNS.Keycloak.ClientId"];
        private static readonly string KeycloakClientSecret = ConfigurationManager.AppSettings["DNS.Keycloak.ClientSecret"];

        private static string accessToken;
        private static readonly object tokenOperationLock = new object();

        private string clientIp;
        private string applicationId;
        public ApiClient(string clientIp, string applicationId)
        {
            this.clientIp = clientIp;
            this.applicationId = applicationId;
        }

        public ApiResult<GetZoneResult> GetZone(GetZoneRequest requestBody) => ExecuteApiOperation(client =>
          {
              var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/Zones/{requestBody.ZoneId}?rrSetType={requestBody.RRSetType}&rrSetName={HttpUtility.UrlEncode(requestBody.RRSetName)}");

              using (request)
              {
                  HttpResponseMessage response = SendRequest(() => client.SendAsync(request), endpointDescription: request.RequestUri.ToString());
                  using (response)
                  {
                      return ApiResult<GetZoneResult>.FromHttpResponse(response);
                  }
              }
          });

        public ApiResult<GetZonesResult[]> GetZones(GetZonesRequest requestBody) => ExecuteApiOperation(client =>
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/Zones?zoneId={HttpUtility.UrlEncode(requestBody.ZoneId)}");

            using (request)
            {
                HttpResponseMessage response = SendRequest(() => client.SendAsync(request), endpointDescription: request.RequestUri.ToString());
                using (response)
                {
                    return ApiResult<GetZonesResult[]>.FromHttpResponse(response);
                }
            }
        });

        public ApiResult<PostZoneConversionResult> PostZoneConversion(PostZoneConversionRequest requestBody) => ExecuteApiOperation(client =>
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/Zones/{requestBody.ZoneId}/conversion");

            using (request)
            {
                HttpResponseMessage response = SendRequest(() => client.SendAsync(request), endpointDescription: request.RequestUri.ToString());
                using (response)
                {
                    return ApiResult<PostZoneConversionResult>.FromHttpResponse(response);
                }
            }
        });

        public ApiResult<PostBackupResult> PostBackup(PostBackupRequest requestBody) => ExecuteApiOperation(client =>
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/Backup/{requestBody.ZoneId}?technorailDomainId={requestBody.DomainId}&domainArticleId={requestBody.ArticleId}&ipAddress={HttpUtility.UrlEncode(requestBody.IpAddress)}");

            using (request)
            {
                HttpResponseMessage response = SendRequest(() => client.SendAsync(request), endpointDescription: request.RequestUri.ToString());
                using (response)
                {
                    return ApiResult<PostBackupResult>.FromHttpResponse(response);
                }
            }
        });

        public ApiResult<PostRRSetResult> PostRRSet(PostRRSetRequest requestBody) => ExecuteApiOperation(client =>
        {
            string contentBody = JsonConvert.SerializeObject(requestBody);
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/RRSets/{requestBody.ZoneId}/record")
            {
                Content = new StringContent(contentBody, Encoding.UTF8, "application/json")
            };

            using (request)
            {
                HttpResponseMessage response = SendRequest(() => client.SendAsync(request), endpointDescription: request.RequestUri.ToString());
                using (response)
                {
                    return ApiResult<PostRRSetResult>.FromHttpResponse(response, contentBody);
                }
            }
        });

        public ApiResult<DeleteRRSetResult> DeleteRRSet(DeleteRRSetRequest requestBody) => ExecuteApiOperation(client =>
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, $"{ApiUrl}/RRSets/{requestBody.ZoneId}/record?name={requestBody.RRSetName}&type={requestBody.RRSetType}");

            using (request)
            {
                HttpResponseMessage response = SendRequest(() => client.SendAsync(request), endpointDescription: request.RequestUri.ToString());
                using (response)
                {
                    return ApiResult<DeleteRRSetResult>.FromHttpResponse(response);
                }
            }
        });

        public ApiResult<PutZoneRecordsResult> PutZoneRecords(PutZoneRecordsRequest requestBody) => ExecuteApiOperation(client =>
        {
            string contentBody = JsonConvert.SerializeObject(requestBody.RRSets);
            var request = new HttpRequestMessage(HttpMethod.Put, $"{ApiUrl}/Zones/{requestBody.ZoneId}/records")
            {
                Content = new StringContent(contentBody, Encoding.UTF8, "application/json")
            };

            using (request)
            {
                HttpResponseMessage response = SendRequest(() => client.SendAsync(request), endpointDescription: request.RequestUri.ToString());
                using (response)
                {
                    return ApiResult<PutZoneRecordsResult>.FromHttpResponse(response, contentBody);
                }
            }
        });

        public ApiResult<GetZoneExtendedResult> GetZoneExtended(GetZoneExtendedRequest requestBody) => ExecuteApiOperation(client =>
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/Zones/{requestBody.ZoneId}/extended");

            using (request)
            {
                HttpResponseMessage response = SendRequest(() => client.SendAsync(request), endpointDescription: request.RequestUri.ToString());
                using (response)
                {
                    return ApiResult<GetZoneExtendedResult>.FromHttpResponse(response);
                }
            }
        });

        public ApiResult<GetOperationResult> GetOperation(GetOperationRequest requestBody) => ExecuteApiOperation(client =>
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}/Operations/{requestBody.OperationId}");

            using (request)
            {
                HttpResponseMessage response = SendRequest(() => client.SendAsync(request), endpointDescription: request.RequestUri.ToString());
                using (response)
                {
                    return ApiResult<GetOperationResult>.FromHttpResponse(response);
                }
            }
        });

        public ApiResult<PostProvisionResult> PostProvision(PostProvisionRequest requestBody) => ExecuteApiOperation(client =>
        {
            string contentBody = JsonConvert.SerializeObject(requestBody);
            var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiUrl}/Zones/{requestBody.ZoneId}/provision")
            {
                Content = new StringContent(contentBody, Encoding.UTF8, "application/json")
            };

            using (request)
            {
                HttpResponseMessage response = SendRequest(() => client.SendAsync(request), endpointDescription: request.RequestUri.ToString());
                using (response)
                {
                    return ApiResult<PostProvisionResult>.FromHttpResponse(response, contentBody);
                }
            }
        });

        private ApiResult<TData> ExecuteApiOperation<TData>(Func<HttpClient, ApiResult<TData>> operation)
        {
            using (HttpClient client = CreateHttpClient())
            {
                client.DefaultRequestHeaders.Authorization = CreateAuthHeader(GetToken(false));
                if (!string.IsNullOrWhiteSpace(applicationId))
                    client.DefaultRequestHeaders.Add("userId", applicationId);
                if (!string.IsNullOrWhiteSpace(clientIp))
                    client.DefaultRequestHeaders.Add("userIp", clientIp);
                ApiResult<TData> result = operation(client);

                if (result.ResponseStatus == HttpStatusCode.Unauthorized)
                {
                    client.DefaultRequestHeaders.Authorization = CreateAuthHeader(GetToken(true));
                    result = operation(client);
                }

                return result;
            }
        }

        private static HttpClient CreateHttpClient()
        {
            var client = new HttpClient();

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            if (RequestTimeoutSec.HasValue)
            {
                client.Timeout = TimeSpan.FromSeconds(RequestTimeoutSec.Value);
            }

            return client;
        }

        private static HttpResponseMessage SendRequest(Func<Task<HttpResponseMessage>> sendingDelegate, string endpointDescription)
        {
            if (!ServicePointManager.SecurityProtocol.HasFlag(SecurityProtocolType.Tls12))
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            }

            try
            {
                return sendingDelegate().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesDns.ERR_DNSPROVIDERAPI_REQUESTFAILURE.AddPar(endpointDescription ?? "(unknown)"), ex);
            }
        }

        private static AuthenticationHeaderValue CreateAuthHeader(string token) => new AuthenticationHeaderValue("Bearer", token);

        private string GetToken(bool refreshToken)
        {
            if (accessToken == null || refreshToken)
            {
                accessToken = null;
                lock (tokenOperationLock)
                {
                    if (accessToken == null)
                    {
                        try
                        {
                            var keykloakInterface = new KeyCloakInterface(KeycloakApiUrl, KeycloakClientId, KeycloakClientSecret);
                            accessToken = keykloakInterface.GetAccessToken();
                        }
                        catch (Exception ex)
                        {
                            throw new WorkflowOperationException(MessageCodesDns.ERR_DNSPROVIDERAPI_KEYCLOAKREQUESTFAILURE, ex);
                        }
                    }
                }
            }
            return accessToken;
        }
    }
}