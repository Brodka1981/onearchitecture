using Aruba.Business.DTO;
using System.Linq;
using System.Net;

namespace Aruba.Workflow.WebApi.Entities
{
    public class ApiRequest
    {
        private UserAuthSsoToken _userAuthSsoToken;
        public UserAuthSsoToken UserAuthSsoToken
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

        public bool IsAsync { get; set; }
        public string ClientIP { get; set; }
        public string AppName { get; set; }
        public string SessionID { get; set; }
        public string RequestID { get; set; }
        public string Version { get; set; }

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

        public void SetToHttpRequestHeaders(WebHeaderCollection webHeaderCollection)
        {
            webHeaderCollection.Clear();
            SetHttpRequestHeaderValue(webHeaderCollection, "content-type", "application/json");

            //SetHttpRequestHeaderValue(webHeaderCollection, "Autorization", string.Format("Basic {0}", token));

            webHeaderCollection[HttpRequestHeader.Authorization] = "Basic " + AuthToken;

            SetHttpRequestHeaderValue(webHeaderCollection, "X-IsAsync", IsAsync.ToString());
            SetHttpRequestHeaderValue(webHeaderCollection, "X-ClientIP", ClientIP);
            SetHttpRequestHeaderValue(webHeaderCollection, "X-AppName", AppName);
            SetHttpRequestHeaderValue(webHeaderCollection, "X-SessionID", SessionID);
            // Do not pass!
            //SetHttpRequestHeaderValue(httpRequestHeaders, "X-RequestID", RequestID);
            SetHttpRequestHeaderValue(webHeaderCollection, "X-Version", Version);
        }

        private void SetHttpRequestHeaderValue(WebHeaderCollection webHeaderCollection, string key, string value)
        {
            if (webHeaderCollection.AllKeys.Contains(key))
                webHeaderCollection.Remove(key);
            webHeaderCollection.Add(key, value);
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

    }

}