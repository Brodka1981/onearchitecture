using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.WebApi.Entities
{   
    public class ApiRequest
    {
        private DTO.UserAuthSsoToken _userAuthSsoToken;
        public DTO.UserAuthSsoToken UserAuthSsoToken
        {
            get
            {   
                return _userAuthSsoToken;
            }
        }
        private string _authToken;
        public string AuthToken 
        {
            get
            {
                return _authToken;
            }
            set 
            {
                _authToken = value;
            }
        }

        public string ContextUsername
        {
            get
            {
                if (UserAuthSsoToken != null)
                    return UserAuthSsoToken.Login;
                return null;
            }
        }
        public string CompanyCode
        {
            get
            {
                if (UserAuthSsoToken != null)
                    return UserAuthSsoToken.CompanyCode;
                return null;
            }
        }
        public string RequestImpersonationLogin
        {
            get
            {
                if (UserAuthSsoToken != null)
                    return UserAuthSsoToken.RequestImpersonationLogin;
                return null;
            }
        }

        public string AuthProvider
        {
            get
            {
                if (UserAuthSsoToken != null)
                    return UserAuthSsoToken.Provider;
                return null;
            }
        }
        public string AuthProviderLogin
        {
            get
            {
                if (UserAuthSsoToken != null)
                    return UserAuthSsoToken.ProviderLogin;
                return null;
            }
        }

        public bool IsAsync { get; set; }
        public string ClientIP { get; set; }
        public string AppName { get; set; }
        public string SessionID { get; set; }
        public string RequestID { get; set; }
        public string Version { get; set; }

        public int? ReferenceId { get; set; }
        public string ReferenceValue { get; set; }

        public ApiRequest()
        {
        }

        public ApiRequest(ApiRequest apiRequest)
            : this()
        {
            AuthToken = apiRequest.AuthToken;
            _userAuthSsoToken = apiRequest.UserAuthSsoToken;
            
            IsAsync = apiRequest.IsAsync;
            ClientIP = apiRequest.ClientIP;
            AppName = apiRequest.AppName;
            SessionID = apiRequest.SessionID;
            RequestID = apiRequest.RequestID;
            Version = apiRequest.Version;
        }

        /// <summary>
        /// Costruttore utilizzato lato web api server
        /// </summary>
        /// <param name="httpRequestMessage"></param>
        public ApiRequest(HttpRequestMessage httpRequestMessage)
            : this()
        {
            if (httpRequestMessage != null)
                RequestID = httpRequestMessage.GetCorrelationId().ToString();

            if (httpRequestMessage == null || httpRequestMessage.Headers == null)
                return;

            SetByHttpRequestHeaders(httpRequestMessage.Headers);
        }

        public ApiRequest(HttpRequest httpRequest)
            : this()
        {
            if (httpRequest == null || httpRequest.Headers == null)
                return;
        }

        private void SetByHttpRequestHeaders(HttpRequestHeaders httpRequestHeaders)
        {
            if (httpRequestHeaders == null)
                return;

            IEnumerable<string> values;

            if (httpRequestHeaders.TryGetValues("X-IsAsync", out values))
            {
                bool b;
                if (bool.TryParse(values.FirstOrDefault(), out b))
                    IsAsync = b;
            }

            if (httpRequestHeaders.TryGetValues("X-ClientIP", out values))
            {
                ClientIP = values.FirstOrDefault();
            }

            if (httpRequestHeaders.TryGetValues("X-AppName", out values))
            {
                AppName = values.FirstOrDefault();
            }

            if (httpRequestHeaders.TryGetValues("X-SessionID", out values))
            {
                SessionID = values.FirstOrDefault();
            }

            // Do not read from headers!
            /*if (httpRequestHeaders.TryGetValues("X-RequestID", out values))
            {
                RequestID = values.FirstOrDefault();
            }*/

            if (httpRequestHeaders.TryGetValues("X-Version", out values))
            {
                Version = values.FirstOrDefault();
            }

            try
            {
                var authHeader = httpRequestHeaders.Authorization;
                if (authHeader != null && !string.IsNullOrEmpty(authHeader.Parameter))
                {
                    _userAuthSsoToken = GetUserAuthSsoTokenFromAuthorizationHeader(authHeader);
                    AuthToken = authHeader.Parameter;
                }
            }
            catch
            { }

        }

        /// <summary>
        /// Costruttore chiamato lato web api client
        /// </summary>
        /// <param name="httpRequestHeaders"></param>
        public void SetToHttpRequestHeaders(HttpRequestHeaders httpRequestHeaders)
        {   
            httpRequestHeaders.Accept.Clear();
            httpRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            
            httpRequestHeaders.Authorization = FormatAuthenticationHeaderValue();

            SetHttpRequestHeaderValue(httpRequestHeaders, "X-IsAsync", IsAsync.ToString());
            SetHttpRequestHeaderValue(httpRequestHeaders, "X-ClientIP", ClientIP);
            SetHttpRequestHeaderValue(httpRequestHeaders, "X-AppName", AppName);
            SetHttpRequestHeaderValue(httpRequestHeaders, "X-SessionID", SessionID);
            // Do not pass!
            //SetHttpRequestHeaderValue(httpRequestHeaders, "X-RequestID", RequestID);
            SetHttpRequestHeaderValue(httpRequestHeaders, "X-Version", Version);
            //SetHttpRequestHeaderValue(httpRequestHeaders, "X-IsVolatile", IsVolatile.ToStringEx());
        }

        private void SetHttpRequestHeaderValue(HttpRequestHeaders httpRequestHeaders, string key, string value)
        {
            if (httpRequestHeaders.Contains(key))
                httpRequestHeaders.Remove(key);
            httpRequestHeaders.Add(key, value);
        }

        private AuthenticationHeaderValue FormatAuthenticationHeaderValue()
        {
            //string authInfo = AuthToken;
            //if (string.IsNullOrEmpty(authInfo))
            //    return null;
            //authInfo = Convert.ToBase64String(Encoding.Default.GetBytes(authInfo));
            //var authValue = new AuthenticationHeaderValue("Basic", authInfo);

            var authValue = new AuthenticationHeaderValue("Basic", AuthToken);
            return authValue;
        }

        protected DTO.UserAuthSsoToken GetUserAuthSsoTokenFromAuthorizationHeader(AuthenticationHeaderValue authenticationHeaderValue)
        {
            if (authenticationHeaderValue != null && !String.IsNullOrWhiteSpace(authenticationHeaderValue.Parameter))
            {
                //string authenticationHeader = Encoding.ASCII.GetString(Convert.FromBase64String(authenticationHeaderValue.Parameter));
                //// TODO: Decrypt
                //return JsonSerializer.StringToObject<DTO.UserAuthSsoToken>(authenticationHeader);
                return DTO.UserAuthSsoToken.FromSsoToken(authenticationHeaderValue.Parameter);
            }
            return null;
        }
    }

    public class ApiRequest<T> : ApiRequest
    {
        public T Body { get; set; }

        public ApiRequest()
        { }

        public ApiRequest(ApiRequest apiRequest)
            : base(apiRequest)
        {
        }

        public ApiRequest(ApiRequest apiRequest, T body) 
            : base(apiRequest)
        {
            Body = body;
        }

        public ApiRequest(HttpRequestMessage httpRequestMessage, T body)
            : base(httpRequestMessage)
        {
            Body = body;
        }
    }

}