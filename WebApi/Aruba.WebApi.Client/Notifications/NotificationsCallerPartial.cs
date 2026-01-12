//using Aruba.Business.DTO;
//using Aruba.Workflow.WebApi.Entities;
//using System;

//namespace Aruba.WebApi.Client.Notifications
//{
//    public static partial class NotificationsCaller
//    {
//        private static ApiRequest<T> GetStandardApiRequest<T>(T body)
//        {
//            return new ApiRequest<T>
//            {
//                AppName = ClientAppName,
//                AuthToken = UserToken,
//                Body = body,
//                ClientIP = ClientIP,
//                IsAsync = false,
//                SessionID = SessionID,
//                Version = ClientVersion
//            };
//        }

//        private static void GenerateToken()
//        {
//            lock (lockGenerateToken)
//            {
//                if (!string.IsNullOrEmpty(UserToken))
//                    return;

//                var authData = new UserAuthData
//                {
//                    Login = UserName,
//                    Password = Password,
//                    Provider = null,
//                    CompanyCode = CompanyCode,
//                    IncludePermissions = false,
//                };

//                var apiRequest = GetStandardApiRequest(authData);

//                var apiResponse = GetCommonWebApiCaller().Authenticate(apiRequest);

//                if (!apiResponse.Success)
//                    throw new Exception(string.Format("Unable to retrieve token.\nResultCode: {0}\nResultMessage: {1}", apiResponse.ResultCode, apiResponse.ResultMessage));
//                else
//                {
//                    UserToken = apiResponse.Body.SsoToken;
//                }
//            }
//        }

//        /// <summary>
//        /// Wrap the WebApi Call and (re-)Generate Token when need.
//        /// </summary>
//        /// <typeparam name="T"></typeparam>
//        /// <param name="func">WebApi call function</param>
//        /// <returns></returns>
//        private static ApiResponse<T> AuthenticatedCallWrapper<T>(Func<ApiResponse<T>> func)
//        {
//            if (string.IsNullOrEmpty(UserToken))
//                GenerateToken();

//            var ret = func.Invoke();

//            //Manage token expired
//            if (!ret.Success && ret.ResultCode != null &&
//                (
//                ret.ResultCode.Equals(MessageCodeAuth.AUTH_TOKEN_KO.Code, StringComparison.InvariantCultureIgnoreCase) ||
//                ret.ResultCode.Equals(MessageCodeAuth.AUTH_LOGIN_KO.Code, StringComparison.InvariantCultureIgnoreCase))
//                )
//            {
//                //If expired generate another token and retry
//                UserToken = null;
//                GenerateToken();
//                ret = func.Invoke();
//            }

//            return ret;
//        }

//        private static WebApiCaller GetNotificationsWebApiCaller()
//        {
//            return new WebApiCaller(WebApiCaller.enWebApiUrlType.Notifications);
//        }

//        private static WebApiCaller GetCommonWebApiCaller()
//        {
//            return new WebApiCaller(WebApiCaller.enWebApiUrlType.Common);
//        }
//    }
//}
