using Aruba.Interfaces.PAT.Common;
using Aruba.Interfaces.PAT.Exceptions;
using Aruba.Interfaces.PAT.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Threading.Tasks;

namespace Aruba.Interfaces.PAT
{
    public class PATClient : IPATClient
    {
        private string _username;
        private string _password;
        private string _url;
        private int _timeout;
        private int _cacheExpired;
        private bool _enableCache;
        private RestClient _client;
        private AuthenticationResult _authInfo;
        private const string _authCacheKey = "PATAuthenticationCacheKey";


        public PATClient(string url, string username, string password, string requestTimeout, bool enableCache = false, int? cacheExpired = null)
        {
            _url = url;
            if (string.IsNullOrEmpty(_url) || string.IsNullOrWhiteSpace(_url))
                throw new NullReferenceException("url is null");
            _username = username;
            if (string.IsNullOrEmpty(_username) || string.IsNullOrWhiteSpace(_username))
                throw new NullReferenceException("username is null");
            _password = password;
            if (string.IsNullOrEmpty(_password) || string.IsNullOrWhiteSpace(_password))
                throw new NullReferenceException("password is null");
            if (string.IsNullOrEmpty(requestTimeout) || !int.TryParse(requestTimeout, out _timeout))
                _timeout = 50000;
            if (cacheExpired == null || !cacheExpired.HasValue)
                _cacheExpired = 30;
            _enableCache = enableCache;
        }

        public bool IsAuthenticated
        {
            get
            {
                return (_authInfo != null) && _authInfo.Success;
            }
        }

        public AuthenticationResult Authenticate()
        {
            //Getting client
            if (_client == null)
            {
                _client = new RestClient(_url);
                _client.Timeout = _timeout;
            }
            //getting auth cache from cacheManager if there is (try 1 to get auth)
            if (_enableCache && !IsAuthenticated)
                _authInfo = ExternalCacheManager.GetCache<AuthenticationResult>(_authCacheKey);
            //getting auth by doing actual auth request (try 2 to get auth)
            if (!IsAuthenticated)
            {
                var request = new RestRequest(ResPATtUrls.LOGIN, Method.POST)
                    .AddParameter("Username", _username, ParameterType.GetOrPost)
                    .AddParameter("Password", _password, ParameterType.GetOrPost);
                request.Timeout = _timeout;
                request.AlwaysMultipartFormData = true;
                var response = ExecuteRequest(request);

                JObject result = JObject.Parse(response.Content);
                _authInfo = new AuthenticationResult
                {
                    RequestToken = result.SelectToken("requestToken").Value<string>(),
                    Success = result.Value<bool>("success")
                };
                //saving auth in cache
                //Cacheing is important in case of if instance of this object is lost and was recreated, but client still have a valid token
                if (_enableCache)
                    ExternalCacheManager.SetCache<AuthenticationResult>(_authCacheKey, _authInfo, TimeSpan.FromMinutes(_cacheExpired));
            }
            return _authInfo;
        }

        public bool UnAuthenticate()
        {
            if (_authInfo == null)
            {
                return true;
            }
            var request = new RestRequest(ResPATtUrls.LOGOUT, Method.POST);
            request.AddParameter("requestToken", _authInfo.RequestToken);
            var response = ExecuteRequest(request);
            JObject result = JObject.Parse(response.Content);
            //removing auth from cache after logout
            InvalidateAuthenticationCache();
            return result.Value<bool>("success");
        }


        
        public Ticket AddProactiveTicket(ProactiveTicketInfo info)
        {
            var request = GetProactiveTicketRequest(info);
            var response = ExecuteRequest(request);
            JObject responseObject = JObject.Parse(response.Content);
            return new Ticket()
            {
                Completed = responseObject.Value<bool>("completed"),
                WorkflowID = responseObject.Value<string>("workflowID")
            };
        }

        #region Async Signature

        public async Task<AuthenticationResult> AuthenticateAsync()
        {
             //Getting client
            if (_client == null)
            {
                _client = new RestClient(_url);
                _client.Timeout = _timeout;
            }
            //getting auth cache from cacheManager if there is (try 1 to get auth)
            if (_enableCache && !IsAuthenticated)
                _authInfo = ExternalCacheManager.GetCache<AuthenticationResult>(_authCacheKey);
            //getting auth by doing actual auth request (try 2 to get auth)
            if (!IsAuthenticated)
            {
                var request = new RestRequest(ResPATtUrls.LOGIN, Method.POST)
                    .AddParameter("Username", _username)
                    .AddParameter("Password", _password);
                request.Timeout = _timeout;
                var response = await ExecuteRequestAsync(request);
                JObject result = JObject.Parse(response.Content);
                _authInfo = new AuthenticationResult
                {
                    RequestToken = result.SelectToken("requestToken").Value<string>(),
                    Success = result.Value<bool>("success")
                };
                //saving auth in cache
                //Cacheing is important in case of if instance of this object is lost and was recreated, but client still have a valid token
                if (_enableCache)
                    ExternalCacheManager.SetCache<AuthenticationResult>(_authCacheKey, _authInfo, TimeSpan.FromMinutes(_cacheExpired));
            }
            return _authInfo;
        }

        public async Task<bool> UnAuthenticateAsync()
        {
            var request = new RestRequest(ResPATtUrls.LOGOUT, Method.POST);
            request.AddParameter("requestToken", _authInfo.RequestToken);
            var response = await ExecuteRequestAsync(request);
            JObject result = JObject.Parse(response.Content);
            //removing auth from cache after logout
            InvalidateAuthenticationCache();
            return result.Value<bool>("success");
        }

        public async Task<Ticket> AddProactiveTicketAsync(ProactiveTicketInfo info)
        {
            var request = GetProactiveTicketRequest(info);
            var response = await ExecuteRequestAsync(request);
            JObject responseObject = JObject.Parse(response.Content);
            return new Ticket()
            {
                Completed = responseObject.Value<bool>("completed"),
                WorkflowID = responseObject.Value<string>("workflowID")
            };
        }

        #endregion


        private void ValidateResponse(IRestResponse response, string serializedRequest)
        {
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
                throw new PATOperationException(serializedRequest, response);
        }

        private void InvalidateAuthenticationCache()
        {
            _authInfo.Success = false;
            _authInfo.RequestToken = string.Empty;
            _authInfo = null;
            if (_enableCache)
                ExternalCacheManager.InvalidateCache(_authCacheKey);
        }

        private IRestResponse ExecuteRequest(IRestRequest request)
        {
            var response = _client.Execute(request);
            ValidateResponse(response, JsonConvert.SerializeObject(request));
            return response;
        }

        private async Task<IRestResponse> ExecuteRequestAsync(IRestRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<IRestResponse>();
            var response = _client.ExecuteAsync(request, (res) =>
            {
                ValidateResponse(res, JsonConvert.SerializeObject(request));
                taskCompletionSource.SetResult(res);
            });
            return await taskCompletionSource.Task;
        }

        private IRestRequest GetProactiveTicketRequest(ProactiveTicketInfo info)
        {
            return new RestRequest(ResPATtUrls.ADD_PROACTIVE_TICKET, Method.POST)
            .AddParameter("IDAnagrafica", info.IDAnagrafica, ParameterType.QueryString)
            .AddParameter("Country", info.Country, ParameterType.QueryString)
            .AddParameter("Company", info.Company, ParameterType.QueryString)
            .AddParameter("Login", info.Login, ParameterType.QueryString)
            .AddParameter("Params", info.Parameters, ParameterType.QueryString)
            .AddParameter("Campagna", info.Campagna, ParameterType.QueryString);
        }
    }
}
