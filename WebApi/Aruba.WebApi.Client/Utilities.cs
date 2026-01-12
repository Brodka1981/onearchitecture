using System;
using System.Collections.Generic;
using System.Net.Http.Headers;

namespace Aruba.WebApi.Client
{
    public class Utilities
    {
        public static void SetHttpRequestHeaders(HttpRequestHeaders httpRequestHeaders, Dictionary<string, string> headers, AuthenticationHeader authentication)
        {
            httpRequestHeaders.Accept.Clear();
            httpRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            if (authentication != null)
                httpRequestHeaders.Authorization = new AuthenticationHeaderValue(authentication.Scheme, authentication.Parameter);

            if (headers != null)
            {
                foreach (var item in headers)
                    SetHttpRequestHeaderValue(httpRequestHeaders, item.Key, item.Value);
            }
        }

        private static void SetHttpRequestHeaderValue(HttpRequestHeaders httpRequestHeaders, string key, string value)
        {
            if (httpRequestHeaders.Contains(key))
                httpRequestHeaders.Remove(key);
            httpRequestHeaders.Add(key, value);
        }

        public static Workflow.WebApi.Entities.ApiRequest<T> LoginAndGetApiRequest<T>(string login, string password, string companyCode)
        {
            var userAuthData = GetUserAuthData(login, password, companyCode);
            return LoginAndGetApiRequest<T>(userAuthData);
        }

        private static Business.DTO.UserAuthData GetUserAuthData(string login, string password, string companyCode)
        {
            var userAuthData = new Business.DTO.UserAuthData();
            userAuthData.Login = login;
            userAuthData.Password = password;
            userAuthData.CompanyCode = companyCode;            
            return userAuthData;
        }

        private static Workflow.WebApi.Entities.ApiRequest<T> LoginAndGetApiRequest<T>(Business.DTO.UserAuthData userAuthData, string appName = null)
        {
            var apiRequest = LoginAndGetApiRequest(userAuthData, appName);
            var apiRequestRet = new Workflow.WebApi.Entities.ApiRequest<T>(apiRequest);
            return apiRequestRet;
        }

        private static Workflow.WebApi.Entities.ApiRequest LoginAndGetApiRequest(Business.DTO.UserAuthData userAuthData, string appName = null)
        {
            var apiRequestAuth = GetApiRequestNew<Business.DTO.UserAuthData>(userAuthData);

            var apiResponseAuth = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).Authenticate(apiRequestAuth);
            if (!apiResponseAuth.Success)
                throw new Exception(apiResponseAuth.ResultMessage);

            var apiRequest = GetApiRequestNew(appName);
            apiRequest.AuthToken = apiResponseAuth.Body.SsoToken;
            return apiRequest;
        }

        private static Workflow.WebApi.Entities.ApiRequest GetApiRequestNew(string appName = null)
        {
            string clientIP = "127.0.0.1";
            string appNameToUse = string.IsNullOrWhiteSpace(appName) ? "Internal-OneArchitecture" : appName;
            string sessionID = Guid.NewGuid().ToString();
            string version = "1.0.0";

            // AUTHENTICATE & GET TOKEN
            var apiRequest = new Workflow.WebApi.Entities.ApiRequest();
            apiRequest.ClientIP = clientIP;
            apiRequest.AppName = appNameToUse;
            apiRequest.SessionID = Guid.NewGuid().ToString();
            apiRequest.Version = version;

            return apiRequest;
        }

        private static Workflow.WebApi.Entities.ApiRequest<T> GetApiRequestNew<T>(T body, string appName = null)
        {
            var apiRequest = GetApiRequestNew(appName);
            var apiRequestRet = new Workflow.WebApi.Entities.ApiRequest<T>(apiRequest, body);
            return apiRequestRet;
        }
    }
}
