using Aruba.Business.ReadModel;
using Aruba.ServiceReferences;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.SysIntConnector
{
    public class KeyCloakSysIntInterface
    {
        private string _apiUrlBase;
        private string _clientId;
        private string _clientSecret;
        private string _username;
        private string _password;
        private string _accessToken;
        private string _grantType;

        public KeyCloakSysIntInterface(string apiUrlBase, string clientId, string clientSecret, string username, string password)
        {
            _clientId = clientId;
            _clientSecret = clientSecret;
            _username = username;
            _password = password;
            _apiUrlBase = apiUrlBase;
            _grantType = "password";
            ServiceManager.SetApplicationTls();
        }

        public KeyCloakSysIntInterface(string apiUrlBase, string clientId, string clientSecret)
        {
            _clientId = clientId;
            _clientSecret = clientSecret;
            _apiUrlBase = apiUrlBase;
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
            catch (Exception ex)
            {
                throw new Exception(string.Format("Error in KeyCloakInterface.GetAccessToken: {0}", ex.ToString()));
            }

        }
    }
}
