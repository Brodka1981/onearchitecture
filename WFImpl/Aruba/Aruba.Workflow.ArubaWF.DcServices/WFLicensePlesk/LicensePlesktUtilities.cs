using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using Aruba.WebApi.Client;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using RM = Aruba.Business.Notifications.Model.ReadModel;


namespace Aruba.Workflow.ArubaWF.DcServices
{
    class LicensePlesktUtilities
    {
        #region Properties
        private static string _clientAppName;
        /// <summary>
        /// Caller Application Name.
        /// (see "Notifications.ClientAppName" key in appSettings)
        /// </summary>
        public static string ClientAppName
        {
            get
            {
                
                if (string.IsNullOrEmpty(_clientAppName))
                {
                    _clientAppName = ConfigurationManager.AppSettings["Notifications.ClientAppName"];

                    if (string.IsNullOrEmpty(_clientAppName))
                    {
                        _clientAppName = NTF.NotificationsCaller.GetCallingAssembly();
                        if (HttpContext.Current != null)
                            _clientAppName = $"{HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority)}{HttpContext.Current.Request.ApplicationPath} ({_clientAppName})";
                    }
                }

                return _clientAppName;
            }
            set { _clientAppName = value; }
        }

        private static string _clientVersion;
        /// <summary>
        /// Caller Application Version.
        /// (see "Notifications.ClientVersion" key in appSettings)
        /// </summary>
        public static string ClientVersion
        {
            get
            {
                if (string.IsNullOrEmpty(_clientVersion))
                    _clientVersion = ConfigurationManager.AppSettings["Notifications.ClientVersion"];
                return _clientVersion;
            }
            set { _clientVersion = value; }
        }

        /// <summary>
        /// Current IP Address.
        /// </summary>
        public static string ClientIP
        {
            get
            {
                try
                {
                    return HttpContext.Current.Request.UserHostAddress;
                }
                catch
                {
                    return GetIPAddress();
                }
            }
        }
 
        /// <summary>
        /// Current SessionID.
        /// </summary>
        public static string SessionID { get { return GetSessionID(); } }

        private static string _userName;
        /// <summary>
        /// Notifications User Name (used for authentication).
        /// (see "Notifications.UserName" key in appSettings)
        /// </summary>
        public static string UserName
        {
            get
            {
                if (string.IsNullOrEmpty(_userName))
                    _userName = ConfigurationManager.AppSettings["Notifications.UserName"];
                return _userName;
            }
            set { _userName = value; }
        }

        private static string _password;
        /// <summary>
        /// Notifications User Password (used for authentication).
        /// (see "Notifications.Password" key in appSettings)
        /// </summary>
        public static string Password
        {
            get
            {
                if (string.IsNullOrEmpty(_password))
                    _password = ConfigurationManager.AppSettings["Notifications.Password"];
                return _password;
            }
            set { _password = value; }
        }

        private static string _companyCode;
        /// <summary>
        /// Notifications User Company Code (used for authentication).
        /// (see "Notifications.CompanyCode" key in appSettings)
        /// </summary>
        public static string CompanyCode
        {
            get
            {
                if (string.IsNullOrEmpty(_companyCode))
                    _companyCode = ConfigurationManager.AppSettings["Notifications.CompanyCode"];
                return _companyCode;
            }
            set { _companyCode = value; }
        }
        private static object lockGenerateToken = new object();
        private static DateTime? lastGeneratedTokenOn;
        /// <summary>
        /// Generated User Authentication Token.
        /// </summary>
        public static string UserToken { get; private set; }
        #endregion
        private static string GetIPAddress()
        {
            var ipHostInfo = Dns.GetHostEntry(Dns.GetHostName());
            var ipAddress = ipHostInfo.AddressList[0];

            return ipAddress.ToString();
        }
        private static string GetSessionID()
        {
            try
            {
                

                if (HttpContext.Current != null && HttpContext.Current.Request != null && HttpContext.Current.Request.Headers != null)
                {
                    var allSessionIds = HttpContext.Current.Request.Headers.GetValues("sessionId");

                    if (allSessionIds != null && allSessionIds.Any())
                    {
                        var sessionId = allSessionIds.First();

                        if (sessionId != null)
                        {
                            return sessionId;
                        }
                    }
                }
                return string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }
        private static ApiRequest<T> GetStandardApiRequest<T>(T body)
        {
            return new ApiRequest<T>
            {
                AppName = ClientAppName,
                AuthToken = UserToken,
                Body = body,
                ClientIP = ClientIP,
                IsAsync = false,
                SessionID = SessionID,
                Version = ClientVersion
            };
        }
        private static ApiRequest GetStandardApiRequest()
        {
            return new ApiRequest(GetStandardApiRequest((bool?)null));
        }

        private static void GenerateToken()
        {
            lock (lockGenerateToken)
            {
                if (!String.IsNullOrEmpty(UserToken) && lastGeneratedTokenOn.HasValue && lastGeneratedTokenOn.Value.AddMinutes(1) > DateTime.Now)
                    return;

                lastGeneratedTokenOn = null;
                UserToken = null;

                var authData = new DTO.UserAuthData
                {
                    Login = UserName,
                    Password = Password,
                    Provider = null,
                    CompanyCode = CompanyCode,
                    IncludePermissions = false,
                };

                var apiRequest = GetStandardApiRequest(authData);

                var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).Authenticate(apiRequest);

                if (!apiResponse.Success)
                    throw new Exception(string.Format("Unable to retrieve token.{3}ResultCode: {0}{3}ResultMessage: {1}{3}ExceptionMessage: {2}", apiResponse.ResultCode, apiResponse.ResultMessage, apiResponse.ExceptionMessage, Environment.NewLine));
                else
                {
                    UserToken = apiResponse.Body.SsoToken;
                    lastGeneratedTokenOn = DateTime.Now;
                }
            }
        }

        /// <summary>
        /// Wrap the WebApi Call and (re-)Generate Token when need.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="func">WebApi call function</param>
        /// <returns></returns>
        private static ApiResponse<T> AuthenticatedCallWrapper<T>(Func<ApiResponse<T>> func)
        {
            if (string.IsNullOrEmpty(UserToken))
                GenerateToken();

            var ret = func.Invoke();

            //Manage token expired
            if (!ret.Success && ret.ResultCode != null &&
                (
                ret.ResultCode.Equals(MessageCodeAuth.AUTH_TOKEN_KO.Code, StringComparison.InvariantCultureIgnoreCase) ||
                ret.ResultCode.Equals(MessageCodeAuth.AUTH_LOGIN_KO.Code, StringComparison.InvariantCultureIgnoreCase))
                )
            {
                //If expired generate another token and retry
                GenerateToken();
                ret = func.Invoke();
            }

            return ret;
        }
        private static RM.Notification GetNotificationByCode(string serviceTypeCode, string notificationTypeCode)
        {
            var apiResponse = AuthenticatedCallWrapper(() =>
            {
                var apiRequest = GetStandardApiRequest();

                var parameters = new List<QueryParameter>();
                parameters.Add(new QueryParameter("serviceTypeCode", serviceTypeCode));
                parameters.Add(new QueryParameter("notificationTypeCode", notificationTypeCode));

                return new WebApiCaller(WebApiCaller.enWebApiUrlType.Notifications).CallEncodedWebApiGet<RM.Notification>(apiRequest, "Notifications", "GetNotificationByCode", parameters.ToArray());
            });

            if (!apiResponse.Success || apiResponse.Body == null)
                throw new Exception(string.Format("Unable to call GetNotificationByCode.{3}ResultCode: {0}{3}ResultMessage: {1}{3}ExceptionMessage: {2}", apiResponse.ResultCode, apiResponse.ResultMessage, apiResponse.ExceptionMessage, Environment.NewLine));

            return apiResponse.Body;
        }

        internal static List<string> GetNotificationParameters(string serviceTypeCode, string notificationTypeCode)
        {

            List<string> retParameters = new List<string>();
            var notification = new RM.Notification();
            notification = GetNotificationByCode(serviceTypeCode, notificationTypeCode);
            List<string> arrayPar = new List<string>();
            if (notification != null)
            {
                if (notification.Parameters != null)
                {
                    // check if exist array parameters
                    var listArray = (notification.Parameters.Where(s => s.ParameterTypeID == 11).Select(s => s.ParameterName).ToList());
                    if (listArray.Count() > 0)
                    {
                        foreach(var items in listArray)
                        {
                            //find all the sub parameters of the array
                            for (int i = 0; i < notification.Parameters.Count(); i++)
                            {
                                if (notification.Parameters[i].ParameterTypeID != 11) { 
                                    string[] itemArray = notification.Parameters[i].ParameterName.Split('.');
                                    if (itemArray.Count() > 1 && itemArray[0].Equals(items))
                                    {
                                        arrayPar.Add(notification.Parameters[i].ParameterName);
                                    }
                                }
                            }
                        }
                    }

                    foreach (var param in notification.Parameters)
                    {
                        bool addPar = true;
                        if (param.ParameterTypeID != 11)
                        {
                            // check if exist in the array parameters list 
                            if (arrayPar.Count() > 0)
                            {
                                if ((arrayPar.Where(s => s == param.ParameterName).Select(s => s).SingleOrDefault()) != null)
                                    addPar = false;
                            }
                        }
                        if(addPar)
                        {
                            retParameters.Add(param.ParameterName);
                        }

                    }
                }
            }
            return retParameters;
        }
        internal static List<NTF.Parameter> normalizeNotificationParameters(List<NTF.Parameter> ntfParameter, List<string> parametersList)
        {
            List<NTF.Parameter> retParameters = new List<NTF.Parameter>();
            
            if (parametersList.Count > 0)
            {
                for (int i = 0; i < parametersList.Count; i++)
                {
                    var param = ntfParameter.Find(x => x.ParameterName == parametersList[i]);
                    if (param != null)
                    {
                        retParameters.Add(ntfParameter.Find(x => x.ParameterName == parametersList[i]));
                    }
                    else {
                        retParameters.Add(new NTF.Parameter(parametersList[i],""));
                    }
                }
            }
            return retParameters;
        }

 

 
    }
}
