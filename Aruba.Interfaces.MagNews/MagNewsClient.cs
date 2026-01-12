using Aruba.Interfaces.MagNews.Common;
using Aruba.Interfaces.MagNews.DTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Threading.Tasks;

namespace Aruba.Interfaces.MagNews
{
    public class MagNewsClient : IDisposable
    {
        bool disposed = false;
        private readonly Uri _baseUrl;
        private readonly string _clientSecret;
        private readonly string _clientId;
        private readonly HttpClient _httpClient;

        /// <summary>
        /// Read _baseUrl, _clientSecret, _clientId from web.config
        /// </summary>
        public MagNewsClient()
            : this(ConfigurationManager.AppSettings["MagNews_ClientId"], 
                   ConfigurationManager.AppSettings["MagNews_ClientSecret"], 
                   ConfigurationManager.AppSettings["MagNews_BaseUrl"])
        { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="clientSecret"></param>
        /// <param name="baseUrl">Ex: https://be.nl.aruba.it/be/</param>
        public MagNewsClient(string clientId, string clientSecret, string baseUrl)
        { 
            _clientId = clientId;
            _clientSecret = clientSecret;
            _baseUrl = new Uri(baseUrl);
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = _baseUrl;
        }

        public async Task<OAuthTokenResponse> RefreshAuthToken(string scope, string refreshToken)
        {
            var parameters = new Dictionary<string, string>();
            parameters.Add("client_id", _clientId);
            parameters.Add("scope", scope);
            parameters.Add("refresh_token", refreshToken);
            parameters.Add("grant_type", "refresh_token");
            parameters.Add("client_secret", _clientSecret);

            var encodedContent = new FormUrlEncodedContent(parameters);

            using (var response = await _httpClient.PostAsync(MagNewsApiEndPoints.OAUTH_TOKEN, encodedContent))
            {
                response.EnsureSuccessStatusCode();

                return await DeserializeResponse<OAuthTokenResponse>(response);
            }
        }

        private async Task<T> DeserializeResponse<T>(HttpResponseMessage responseMessage)
        {
            var responseString = await responseMessage.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(responseString);
        }

        #region IDisposable implementation

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (disposed)
                return;

            if (disposing)
            {
                if (_httpClient != null)
                {
                    _httpClient.Dispose();
                }                
            }

            // Free any unmanaged objects here.
            //
            disposed = true;
        }

        ~MagNewsClient()
        {
            Dispose(false);
        }

        #endregion
    }
}
