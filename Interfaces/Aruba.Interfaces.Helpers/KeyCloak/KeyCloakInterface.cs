using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Authentication;
using System.Threading;

namespace Aruba.Interfaces.Helpers.KeyCloak
{
    public class KeyCloakInterface
    {
        private string _apiUrlBase;
        private string _clientId;
        private string _clientSecret;
        private string _username;
        private string _password;
        private string _accessToken;
        private string _grantType;
        private string _scope;

        public KeyCloakInterface(string apiUrlBase, string clientId, string clientSecret, string username, string password)
        {
            _clientId = clientId;
            _clientSecret = clientSecret;
            _username = username;
            _password = password;
            _apiUrlBase = apiUrlBase;
            _grantType = "password";
            ServiceManager.SetApplicationTls();
        }

        public KeyCloakInterface(string apiUrlBase, string clientId, string clientSecret, string username, string password, string scope)
        {
            _clientId = clientId;
            _clientSecret = clientSecret;
            _username = username;
            _password = password;
            _apiUrlBase = apiUrlBase;
            _scope = scope;
            _grantType = "password";
            ServiceManager.SetApplicationTls();
        }

        public KeyCloakInterface(string apiUrlBase, string clientId, string clientSecret)
        {
            _clientId = clientId;
            _clientSecret = clientSecret;
            _apiUrlBase = apiUrlBase;
            _grantType = "client_credentials";
            ServiceManager.SetApplicationTls();
        }

        public KeyCloakInterface(string apiUrlBase, string clientId, string clientSecret, string scope)
        {
            _clientId = clientId;
            _clientSecret = clientSecret;
            _apiUrlBase = apiUrlBase;
            _scope = scope;
            _grantType = "client_credentials";
            ServiceManager.SetApplicationTls();
        }

        public string GetAccessToken(bool? forceCreateNew = null)
        {
            try
            {
                if (_accessToken == null || forceCreateNew == true)
                {
                    using (var httpClient = new HttpClient())
                    {
                        using (var request = new HttpRequestMessage(new HttpMethod("POST"), _apiUrlBase))
                        {
                            var contentList = new List<string>();
                            contentList.Add($"client_id={Uri.EscapeDataString(_clientId)}");
                            contentList.Add($"client_secret={Uri.EscapeDataString(_clientSecret)}");
                            contentList.Add($"grant_type=" + _grantType);

                            if (!string.IsNullOrEmpty(_scope))
                                contentList.Add($"scope=" + _scope);

                            if (_grantType == "password")
                            {
                                contentList.Add($"username={Uri.EscapeDataString(_username)}");
                                contentList.Add($"password={Uri.EscapeDataString(_password)}");
                            }

                            request.Content = new StringContent(string.Join("&", contentList));
                            request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/x-www-form-urlencoded");
                            var response = httpClient.SendAsync(request).Result;
                            var oauth2Response = JsonConvert.DeserializeObject<OAuth2GetTokenResponse>(response.Content.ReadAsStringAsync().Result);
                            if (oauth2Response != null)
                            {
                                if (!string.IsNullOrWhiteSpace(oauth2Response.access_token))
                                {
                                    _accessToken = oauth2Response.access_token;
                                }
                                else
                                {
                                    throw new Exception(string.Format("{0} - {1}", oauth2Response.error, oauth2Response.error_description));
                                }
                            }
                            else
                            {
                                throw new Exception("Response null");
                            }
                        }
                    }
                }

                return _accessToken;
            }
            catch (InvalidCredentialException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("Error in KeyCloakInterface.GetAccessToken: {0}", ex.ToString()));
            }
        }

        public string GetAccessToken(CancellationToken cancellationToken)
        {
            using (var client = new HttpClient())
            {
                var contentList = new List<string>();
                contentList.Add($"client_id={Uri.EscapeDataString(_clientId)}");
                contentList.Add($"client_secret={Uri.EscapeDataString(_clientSecret)}");
                contentList.Add($"grant_type=" + _grantType);

                if (!string.IsNullOrWhiteSpace(_scope))
                    contentList.Add($"scope=" + _scope);

                if (_grantType == "password")
                {
                    contentList.Add($"username={Uri.EscapeDataString(_username)}");
                    contentList.Add($"password={Uri.EscapeDataString(_password)}");
                }

                var request = new HttpRequestMessage(HttpMethod.Post, _apiUrlBase);
                request.Content = new StringContent(string.Join("&", contentList));
                request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/x-www-form-urlencoded");
                using (request)
                {
                    if (!ServicePointManager.SecurityProtocol.HasFlag(SecurityProtocolType.Tls12))
                    {
                        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                    }

                    try
                    {
                        HttpResponseMessage response = client.SendAsync(request, cancellationToken).GetAwaiter().GetResult();
                        using (response)
                        {
                            return GetAccessTokenFromHttpResponse(response);
                        }
                    }
                    catch (WorkflowOperationException)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        throw new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_USERTOKEN_REQUESTFAILURE.AddPar(_apiUrlBase), ex);
                    }
                }
            }
        }

        private static string GetAccessTokenFromHttpResponse(HttpResponseMessage response)
        {
            string responseContent = null;
            try
            {
                responseContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_USERTOKEN_RESPONSEERROR, ex);
            }

            OAuth2GetTokenResponse payload = null;
            try
            {
                payload = JsonConvert.DeserializeObject<OAuth2GetTokenResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_USERTOKEN_RESPONSEPARSEFAILURE.AddPar(responseContent), ex);
            }

            if (!string.IsNullOrWhiteSpace(payload.error))
            {
                if (payload.error == "invalid_grant")
                    throw new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_USERTOKEN_INVALIDRESPONSE_INVALIDGRANT.AddPar(payload.error, payload.error_description));
                else
                    throw new WorkflowOperationException(MessageCodesSSO.ERR_ARUBACORESSO_USERTOKEN_INVALIDRESPONSE_GENERAL.AddPar(payload.error, payload.error_description));
            }
            return payload.access_token;
        }
    }
}