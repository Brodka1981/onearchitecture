using Aruba.Workflow.WebApi.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.WebApi.Client.Notifications
{
    public static class NotificationsCaller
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
                        _clientAppName = GetCallingAssembly();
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


        #region Public Methods
        /// <summary>
        /// Enqueues a notification to be sent (NotificationsV2 system).
        /// </summary>
        /// <param name="serviceType">The string value that match with the Service Type Code of the notification to be sent.</param>
        /// <param name="notificationType">The string value that match with the Notification Type Code of the notification to be sent.</param>
        /// <param name="recipients">The list of the notification's recepients.</param>
        /// <param name="parameters">The list of the notification's parameters.</param>
        /// <param name="languageIsoCode">The Language Iso Code (IT, EN, ...) of the notification to be sent.</param>
        /// <param name="additionalInfo">Some additional fields such as CompanyID, CustomerID, OrderID and ServiceID.</param>
        /// <param name="customInfo">An object stored as is with custom info. Object should be a complex type. If need to store an array you should encapsulate it in a complex type with an array property.</param>
        /// <param name="attachments">The list of temp attachments ids generated with UploadTempAttachment method.</param>
        public static void SendNotification(string serviceType, string notificationType, List<Recipient> recipients, List<Parameter> parameters,
            string languageIsoCode = null, AdditionalInfo additionalInfo = null, object customInfo = null, List<Guid> attachments = null)
        {
            var apiResponse = AuthenticatedCallWrapper(() =>
            {
                var apiRequest = GetStandardApiRequest(new SendNotification
                {
                    ServiceTypeCode = serviceType,
                    NotificationTypeCode = notificationType,
                    LanguageIsoCode = languageIsoCode,
                    Parameters = parameters,
                    Recipients = recipients,
                    AdditionalInfo = additionalInfo,
                    CustomInfo = ParseCustomInfo(customInfo),
                    Attachments = attachments
                });

                return new WebApiCaller(WebApiCaller.enWebApiUrlType.Notifications).CallEncodedWebApiPost<SendNotification, bool?>(apiRequest, "Notifications", "SendNotification");
            });

            if (!apiResponse.Success)
                throw new Exception(string.Format("Unable to Send Notification.{3}ResultCode: {0}{3}ResultMessage: {1}{3}ExceptionMessage: {2}", apiResponse.ResultCode, apiResponse.ResultMessage, apiResponse.ExceptionMessage, Environment.NewLine));
        }


        /// <summary>
        /// Enqueues a notification to be sent (NotificationsV2 system).
        /// </summary>
        /// <param name="serviceType">An enum value that match with the Service Type Code of the notification to be sent.</param>
        /// <param name="notificationType">An enum value that match with the Notification Type Code of the notification to be sent.</param>
        /// <param name="recipients">The list of the notification's recepients.</param>
        /// <param name="parameters">The list of the notification's parameters.</param>
        /// <param name="languageIsoCode">The Language Iso Code (IT, EN, ...) of the notification to be sent.</param>
        /// <param name="additionalInfo">Some additional fields such as CompanyID, CustomerID, OrderID and ServiceID.</param>
        /// <param name="customInfo">An object stored as is with custom info. Object should be a complex type. If need to store an array you should encapsulate it in a complex type with an array property.</param>
        /// <param name="attachments">The list of temp attachments ids generated with UploadTempAttachment method.</param>
        public static void SendNotification(ServiceTypes serviceType, NotificationTypes notificationType, List<Recipient> recipients, List<Parameter> parameters,
            string languageIsoCode = null, AdditionalInfo additionalInfo = null, object customInfo = null, List<Guid> attachments = null)
        {
            var apiResponse = AuthenticatedCallWrapper(() =>
            {
                var apiRequest = GetStandardApiRequest(new SendNotification
                {
                    ServiceTypeCode = serviceType.ToString(),
                    NotificationTypeCode = notificationType.ToString(),
                    LanguageIsoCode = languageIsoCode,
                    Parameters = parameters,
                    Recipients = recipients,
                    AdditionalInfo = additionalInfo,
                    CustomInfo = ParseCustomInfo(customInfo),
                    Attachments = attachments
                });

                return new WebApiCaller(WebApiCaller.enWebApiUrlType.Notifications).CallEncodedWebApiPost<SendNotification, bool?>(apiRequest, "Notifications", "SendNotification");
            });

            if (!apiResponse.Success)
                throw new Exception(string.Format("Unable to Send Notification.{3}ResultCode: {0}{3}ResultMessage: {1}{3}ExceptionMessage: {2}", apiResponse.ResultCode, apiResponse.ResultMessage, apiResponse.ExceptionMessage, Environment.NewLine));
        }

        /// <summary>
        /// Enqueues a notification to be sent (NotificationsV2 system).
        /// </summary>
        /// <param name="serviceType">An enum value that match with the Service Type Code of the notification to be sent.</param>
        /// <param name="notificationType">An enum value that match with the Notification Type Code of the notification to be sent.</param>
        /// <param name="addresses">[OBSOLETE] The list of the notification's recepients.</param>
        /// <param name="parameters">The list of the notification's parameters.</param>
        /// <param name="languageIsoCode">The Language Iso Code (IT, EN, ...) of the notification to be sent.</param>
        /// <param name="additionalInfo">Some additional fields such as CompanyID, CustomerID, OrderID and ServiceID.</param>
        /// <param name="customInfo">An object stored as is with custom info. Object should be a complex type. If need to store an array you should encapsulate it in a complex type with an array property.</param>
        /// <param name="attachments">The list of temp attachments ids generated with UploadTempAttachment method.</param>
        [Obsolete("Use the method SendNotification with the recipients field instead of addresses field.")]
        public static void SendNotification(ServiceTypes serviceType, NotificationTypes notificationType, List<string> addresses, List<Parameter> parameters,
            string languageIsoCode = null, AdditionalInfo additionalInfo = null, object customInfo = null, List<Guid> attachments = null)
        {
            var apiResponse = AuthenticatedCallWrapper(() =>
             {
                 var apiRequest = GetStandardApiRequest(new SendNotification
                 {
                     ServiceTypeCode = serviceType.ToString(),
                     NotificationTypeCode = notificationType.ToString(),
                     LanguageIsoCode = languageIsoCode,
                     Parameters = parameters,
                     Addresses = addresses,
                     AdditionalInfo = additionalInfo,
                     CustomInfo = ParseCustomInfo(customInfo),
                     Attachments = attachments
                 });

                 return new WebApiCaller(WebApiCaller.enWebApiUrlType.Notifications).CallEncodedWebApiPost<SendNotification, bool?>(apiRequest, "Notifications", "SendNotification");
             });

            if (!apiResponse.Success)
                throw new Exception(string.Format("Unable to Send Notification.{3}ResultCode: {0}{3}ResultMessage: {1}{3}ExceptionMessage: {2}", apiResponse.ResultCode, apiResponse.ResultMessage, apiResponse.ExceptionMessage, Environment.NewLine));
        }

        /// <summary>
        /// Upload a temporary attachment.
        /// </summary>
        /// <param name="filePath">The path of the file.</param>
        /// <param name="fileName">The name of the file. If null use the path.</param>
        /// <returns>The guid of the uploaded file.</returns>
        public static Guid UploadTempAttachment(string filePath, string fileName = null)
        {
            return UploadTempAttachment(new FileData("File", filePath, fileName));
        }

        /// <summary>
        /// Upload a temporary attachment.
        /// </summary>
        /// <param name="fileContent">The content of the file.</param>
        /// <param name="fileName">The name of the file.</param>
        /// <returns>The guid of the uploaded file.</returns>
        public static Guid UploadTempAttachment(byte[] fileContent, string fileName)
        {
            return UploadTempAttachment(new FileData("File", fileContent, fileName));
        }

        /// <summary>
        /// Checks if a notification has been sent.
        /// </summary>
        /// <param name="serviceType">The service type code [Required]</param>
        /// <param name="notificationType">The notification type code [Required]</param>
        /// <param name="orderId">The notification's order Id [Optional]</param>
        /// <param name="serviceId">The notification's service Id [Optional]</param>
        /// <param name="contractCode">The notification's contract code [Optional]</param>
        /// <param name="uniqueContextCode">The notification's unique context code [Optional]</param>
        /// <returns>True if the notification has been sent.</returns>
        public static bool IsNotificationSent(ServiceTypes serviceType, NotificationTypes notificationType,
            string orderId = null, int? serviceId = null, string contractCode = null, string uniqueContextCode = null)
        {
            var apiResponse = AuthenticatedCallWrapper(() =>
            {
                var apiRequest = GetStandardApiRequest();

                var parameters = new List<QueryParameter>();
                parameters.Add(new QueryParameter("serviceTypeCode", serviceType.ToString()));
                parameters.Add(new QueryParameter("notificationTypeCode", notificationType.ToString()));

                if (!string.IsNullOrEmpty(orderId)) parameters.Add(new QueryParameter("orderId", orderId));
                if (serviceId.HasValue) parameters.Add(new QueryParameter("serviceId", serviceId.Value));
                if (!string.IsNullOrEmpty(contractCode)) parameters.Add(new QueryParameter("contractCode", contractCode));
                if (!string.IsNullOrEmpty(uniqueContextCode)) parameters.Add(new QueryParameter("uniqueContextCode", uniqueContextCode));

                return new WebApiCaller(WebApiCaller.enWebApiUrlType.Notifications).CallEncodedWebApiGet<bool?>(apiRequest, "Notifications", "IsNotificationSent", parameters.ToArray());
            });

            if (!apiResponse.Success || !apiResponse.Body.HasValue)
                throw new Exception(string.Format("Unable to call IsNotificationSent.{3}ResultCode: {0}{3}ResultMessage: {1}{3}ExceptionMessage: {2}", apiResponse.ResultCode, apiResponse.ResultMessage, apiResponse.ExceptionMessage, Environment.NewLine));

            return apiResponse.Body.Value;
        }


        /// <summary>
        /// Performs a search among delivery data.
        /// All filters are optional except for pageNum and pageSize.
        /// </summary>
        /// <param name="pageNum">Nr of the page.</param>
        /// <param name="pageSize">Nr of items per page.</param>
        /// <param name="recipient">The recipient.</param>
        /// <param name="serviceTypeCode">The service type code.</param>
        /// <param name="notificationTypeCode">The notification type code.</param>
        /// <param name="customerId">The customer id.</param>
        /// <param name="companyId">The company id.</param>
        /// <param name="channelId">The channel id.</param>
        /// <param name="statusId">The status id.</param>
        /// <param name="languageId">The language id.</param>
        /// <param name="orderId">The order id.</param>
        /// <param name="serviceId">The service id.</param>
        /// <param name="contractCode">The contract code.</param>
        /// <param name="uniqueContextCode">The unique context code.</param>
        /// <param name="startDate">The Start Date by which filter the results (optional)</param>
        /// <param name="endDate">The End Date by which filter the results (optional)</param>
        /// <param name="sortBy">
        /// Sort by:
        /// - NotificationEventID
        /// - DeliveryDataID
        /// - ServiceTypeCode
        /// - NotificationTypeCode
        /// - Priority
        /// - StatusID
        /// - ChannelID
        /// - FormatID
        /// - LanguageID
        /// - LanguageIsoCode
        /// - CustomerID
        /// - CompanyID
        /// - OrderID
        /// - ServiceID
        /// - Sender
        /// - Recipient
        /// - MaxRetries
        /// - Retries
        /// - ParentMessageID
        /// - CreatedOnUtc
        /// - CreatedBy
        /// - ModifiedOnUtc
        /// - ModifiedBy
        /// - ContractCode
        /// - UniqueContextCode
        /// </param>
        /// <param name="sortMode">Sort mode (asc or desc).</param>
        /// <returns>Paginated list of delivery data.</returns>
        public static Interfaces.Common.PaginatedResult<RM.DeliveryData> GetDeliveryData(int pageNum, int pageSize, string recipient = null,
            string serviceTypeCode = null, string notificationTypeCode = null, int? customerId = null, int? companyId = null,
            int? channelId = null, int? statusId = null, int? languageId = null, string orderId = null, int? serviceId = null,
            string contractCode = null, string uniqueContextCode = null, DateTime? startDate = null, DateTime? endDate = null,
            string sortBy = null, string sortMode = null)
        {
            var apiResponse = AuthenticatedCallWrapper(() =>
            {
                var apiRequest = GetStandardApiRequest();

                var parameters = new List<QueryParameter>();
                parameters.Add(new QueryParameter("pageNum", pageNum));
                parameters.Add(new QueryParameter("pageSize", pageSize));
                if (!string.IsNullOrEmpty(recipient)) parameters.Add(new QueryParameter("recipient", recipient));
                if (!string.IsNullOrEmpty(serviceTypeCode)) parameters.Add(new QueryParameter("serviceTypeCode", serviceTypeCode));
                if (!string.IsNullOrEmpty(notificationTypeCode)) parameters.Add(new QueryParameter("notificationTypeCode", notificationTypeCode));
                if (customerId.HasValue) parameters.Add(new QueryParameter("customerId", customerId));
                if (companyId.HasValue) parameters.Add(new QueryParameter("companyId", companyId));
                if (channelId.HasValue) parameters.Add(new QueryParameter("channelId", channelId));
                if (statusId.HasValue) parameters.Add(new QueryParameter("statusId", statusId));
                if (languageId.HasValue) parameters.Add(new QueryParameter("languageId", languageId));
                if (!string.IsNullOrEmpty(orderId)) parameters.Add(new QueryParameter("orderId", orderId));
                if (serviceId.HasValue) parameters.Add(new QueryParameter("serviceId", serviceId));
                if (!string.IsNullOrEmpty(contractCode)) parameters.Add(new QueryParameter("contractCode", contractCode));
                if (!string.IsNullOrEmpty(uniqueContextCode)) parameters.Add(new QueryParameter("uniqueContextCode", uniqueContextCode));
                if (startDate.HasValue) parameters.Add(new QueryParameter("startDate", startDate));
                if (endDate.HasValue) parameters.Add(new QueryParameter("endDate", endDate));
                if (!string.IsNullOrEmpty(sortBy)) parameters.Add(new QueryParameter("sortBy", sortBy));
                if (!string.IsNullOrEmpty(sortMode)) parameters.Add(new QueryParameter("sortMode", sortMode));

                return new WebApiCaller(WebApiCaller.enWebApiUrlType.Notifications).CallEncodedWebApiGet<Interfaces.Common.PaginatedResult<RM.DeliveryData>>(apiRequest, "DeliveryData", "GetDeliveryData", parameters.ToArray());
            });

            if (!apiResponse.Success || apiResponse.Body == null)
                throw new Exception(string.Format("Unable to call GetDeliveryData.{3}ResultCode: {0}{3}ResultMessage: {1}{3}ExceptionMessage: {2}", apiResponse.ResultCode, apiResponse.ResultMessage, apiResponse.ExceptionMessage, Environment.NewLine));

            return apiResponse.Body;
        }

        /// <summary>
        /// Returns the details of a specific delivery data.
        /// </summary>
        /// <param name="deliveryDataID">The delivery data id.</param>
        public static RM.DeliveryDataDetails GetDeliveryDataDetails(long deliveryDataID)
        {
            var apiResponse = AuthenticatedCallWrapper(() =>
            {
                var apiRequest = GetStandardApiRequest();

                var parameters = new List<QueryParameter>();
                parameters.Add(new QueryParameter("deliveryDataID", deliveryDataID));

                return new WebApiCaller(WebApiCaller.enWebApiUrlType.Notifications).CallEncodedWebApiGet<RM.DeliveryDataDetails>(apiRequest, "DeliveryData", "GetDeliveryDataDetails", parameters.ToArray());
            });

            if (!apiResponse.Success || apiResponse.Body == null)
                throw new Exception(string.Format("Unable to call GetDeliveryDataDetails.{3}ResultCode: {0}{3}ResultMessage: {1}{3}ExceptionMessage: {2}", apiResponse.ResultCode, apiResponse.ResultMessage, apiResponse.ExceptionMessage, Environment.NewLine));

            return apiResponse.Body;
        }

        #endregion


        #region Private Methods

        private static Guid UploadTempAttachment(FileData file)
        {
            var apiResponse = AuthenticatedCallWrapper(() =>
            {
                var apiRequest = GetStandardApiRequest();
                return new WebApiCaller(WebApiCaller.enWebApiUrlType.Notifications).CallEncodedWebApiPostFormData<Guid?>(apiRequest, "File", "UploadTempAttachment",
                    new List<FileData>() { file });
            });

            if (!apiResponse.Success)
                throw new Exception(string.Format("Unable to Upload Temp Attachment.{3}ResultCode: {0}{3}ResultMessage: {1}{3}ExceptionMessage: {2}", apiResponse.ResultCode, apiResponse.ResultMessage, apiResponse.ExceptionMessage, Environment.NewLine));

            return apiResponse.Body.Value;
        }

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

        /// <summary>
        /// Prevent to store a simple struct or array without a Root property.
        /// </summary>
        /// <param name="customInfo">Object to be parsed</param>
        /// <returns>The parsed JObject</returns>
        private static JObject ParseCustomInfo(object customInfo)
        {
            object result;

            if (customInfo == null)
                return null;

            var type = customInfo.GetType();

            //If is a struct (int, long, string, etc.) add a root "Value" property
            if (type.IsValueType || customInfo is string)
                result = new { Value = customInfo };
            //If is a Dictionary add a root "DictionaryValues" property
            else if (customInfo is System.Collections.IDictionary)
                result = new { DictionaryValues = customInfo };
            //If is an array add a root "ArrayValues" property
            else if (customInfo is System.Collections.ICollection)
                result = new { ArrayValues = customInfo };
            //Otherwise return the complex type
            else
                result = customInfo;

            return JObject.FromObject(result);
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

        public static string GetCallingAssembly()
        {
            try
            {
                var thisAssemblyName = typeof(NotificationsCaller).Assembly.FullName;
                var st = new System.Diagnostics.StackTrace();
                for (int i = 1; i < st.FrameCount; i++)
                {
                    var f = st.GetFrame(i);
                    var assemblyName = f.GetMethod().DeclaringType.Assembly.FullName;
                    if (assemblyName != thisAssemblyName)
                        return assemblyName;
                }
                return thisAssemblyName;
            }
            catch
            {
                return string.Empty;
            }
        }

        #endregion
    }
}
