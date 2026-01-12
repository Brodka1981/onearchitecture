using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Aruba.Workflow.WebApi.Entities;

using System.Net.Http;
using System.Net;
using System.Net.Http.Headers;
using System.Linq;

using System.Web;
using System.Net.Sockets;
using System.Configuration;
using System.Data.SqlClient;

namespace Aruba.Log
{
    public static class Logger
    {
        
        private static readonly bool TruncateContent = ConfigurationManager.AppSettings.Get("TruncateLoggingBodyMessage").ToBool();
        private static readonly int MaxBodyLength = 4000;
        
        private static readonly bool EnableLoggingBodyMessage = ConfigurationManager.AppSettings.Get("EnableLoggingBodyMessage").ToBool();
        
        private const string HttpContextKeys_MSGPROVIDER = "MSGPROVIDER";
        private const string HttpContextKeys_MESSAGEID = "MESSAGEID";
        private const string HttpContextKeys_AUTHCACHEUSED = "AUTHCACHEUSED";

        private static readonly string ConnectionString = ConfigurationManager.ConnectionStrings["ArubaWebApiLog"].ToStringEx("Data Source=ArubaWebApiLog.db.aruba;Initial Catalog=ArubaWebApiLog;Integrated Security=true;MultipleActiveResultSets=True");
        
        // Log Enabled
        public static readonly bool LogEnabled = ConfigurationManager.AppSettings.Get("LogEnabled").ToBool(true);
        
        // Log Levels Enabled
        private static readonly List<string> LogLevelsEnabled = ConfigurationManager.AppSettings.Get("LogLevelsEnabled").ToStringEx("INFO,ERROR").ToListString(',');
        
        private static bool? _logLevel_INFO_Enabled;
        public static bool LogLevel_INFO_Enabled
        {
            get
            {   
                if (_logLevel_INFO_Enabled == null)
                    _logLevel_INFO_Enabled = LogLevelsEnabled.Exists(x => x == "INFO");
                return _logLevel_INFO_Enabled.GetValueOrDefault();
            }
        }

        private static bool? _logLevel_ERROR_Enabled;
        public static bool LogLevel_ERROR_Enabled
        {
            get
            {
                if (_logLevel_ERROR_Enabled == null)
                    _logLevel_ERROR_Enabled = LogLevelsEnabled.Exists(x => x == "ERROR");
                return _logLevel_ERROR_Enabled.GetValueOrDefault();
            }
        }
        

        // Log Type Enabled
        public static readonly List<string> LogTypesEnabled = ConfigurationManager.AppSettings.Get("LogTypesEnabled").ToStringEx("REQUEST,RESPONSE,APPLICATIONERROR").ToListString(',');
        
        private static bool? _logType_REQUEST_Enabled;
        public static bool LogType_REQUEST_Enabled
        {
            get
            {
                if (_logType_REQUEST_Enabled == null)
                    _logType_REQUEST_Enabled = LogTypesEnabled.Exists(x => x == "REQUEST");
                return _logType_REQUEST_Enabled.GetValueOrDefault();
            }
        }

        private static bool? _logType_RESPONSE_Enabled;
        public static bool LogType_RESPONSE_Enabled
        {
            get
            {
                if (_logType_RESPONSE_Enabled == null)
                    _logType_RESPONSE_Enabled = LogTypesEnabled.Exists(x => x == "RESPONSE");
                return _logType_RESPONSE_Enabled.GetValueOrDefault();
            }
        }

        private static bool? _logType_APPLICATIONERROR_Enabled;
        public static bool LogType_APPLICATIONERROR_Enabled
        {
            get
            {
                if (_logType_APPLICATIONERROR_Enabled == null)
                    _logType_APPLICATIONERROR_Enabled = LogTypesEnabled.Exists(x => x == "APPLICATIONERROR");
                return _logType_APPLICATIONERROR_Enabled.GetValueOrDefault();
            }
        }
        

        private static string _localIPAddress;
        private static string LocalIPAddress
        {
            get
            {
                if (string.IsNullOrEmpty(_localIPAddress))
                    _localIPAddress = GetLocalIPAddress();
                return _localIPAddress;
            }
        }

        static Logger()
        {   
        }
        
        public static LogInfo LogRequest(HttpRequestMessage request, out Task task)
        {
            if (!LogType_REQUEST_Enabled && !LogType_RESPONSE_Enabled)
            {
                task = null;
                return null;
            }

            var logInfo = new LogInfo();
            LoggingLevel loggingLevel = LoggingLevel.Info;
            logInfo.LogType = "REQUEST";
            
            try
            {
                // Get Request
                ApiRequest apiRequest = null;
                try
                {
                    apiRequest = new ApiRequest(request);
                }
                catch { }
                string requestBody = "";
                if (EnableLoggingBodyMessage)
                {
                    if (request.Content != null)
                    {
                        try
                        {
                            requestBody = request.Content.ReadAsStringAsync().Result ?? "[n/a]";
                            if (TruncateContent && requestBody.Length > MaxBodyLength)
                                requestBody = string.Format("{0}...", requestBody.Substring(0, MaxBodyLength - 3));
                            if (requestBody.IndexOf("password", StringComparison.InvariantCultureIgnoreCase) != -1 ||
                                requestBody.IndexOf("pwd", StringComparison.InvariantCultureIgnoreCase) != -1)
                                requestBody = "[redacted]";
                        }
                        catch { }
                    }
                }

                string controllerName = "";
                string actionName = "";
                var routeData = request.GetRouteData();
                if (routeData != null)
                {
                    controllerName = routeData.Values.Where(x => x.Key == "controller").Select(x => x.Value.ToString()).FirstOrDefault();
                    actionName = routeData.Values.Where(x => x.Key == "action").Select(x => x.Value.ToString()).FirstOrDefault();
                }

                // LogInfo
                logInfo.Request_Date = DateTime.Now;

                logInfo.Request_RequestUri = request.RequestUri.ToString();
                logInfo.Request_Controller = controllerName;
                logInfo.Request_Action = actionName;
                logInfo.Request_Method = request.Method.Method;
                logInfo.Request_QueryString = request.RequestUri.Query;
                logInfo.Request_Body = requestBody;
                logInfo.Request_ContextUsername = apiRequest != null ? apiRequest.ContextUsername : null;
                logInfo.Request_CompanyCode = apiRequest != null ? apiRequest.CompanyCode : null;
                logInfo.Request_ImpersonationLogin = apiRequest != null ? apiRequest.RequestImpersonationLogin : null;
                logInfo.AuthProvider = apiRequest != null ? apiRequest.AuthProvider : null;
                logInfo.AuthProviderLogin = apiRequest != null ? apiRequest.AuthProviderLogin : null;

                logInfo.Request_ContentType = request.Content != null && request.Content.Headers.ContentType  != null ? request.Content.Headers.ContentType.ToString() : null;
                logInfo.Request_ContentLength = request.Content != null ? request.Content.Headers.ContentLength : null;
                logInfo.Request_Headers = GetRequestHeaderInfo(request.Headers);
                logInfo.Request_IsAsync = apiRequest != null ? (bool?)apiRequest.IsAsync : null;
                logInfo.Request_ClientIP = apiRequest != null ? apiRequest.ClientIP : null;
                logInfo.Request_AppName = apiRequest != null ? apiRequest.AppName : null;
                logInfo.Request_SessionID = apiRequest != null ? apiRequest.SessionID : null;
                logInfo.Request_RequestID = apiRequest != null ? apiRequest.RequestID : null;
                logInfo.Request_Version = apiRequest != null ? apiRequest.Version : null;

                logInfo.ServerIp = LocalIPAddress;

                logInfo.IsDebug = System.Diagnostics.Debugger.IsAttached;
            }
            catch (Exception ex)
            {
                loggingLevel = LoggingLevel.Error;
                logInfo.LogException = ex.ToString();
            }
            
            var message = logInfo.LogType;

            if (!LogType_REQUEST_Enabled)
            {
                task = null;
                return logInfo;
            }

            task = Task.Factory.StartNew(() => { LogBase(loggingLevel, logInfo, message); }, TaskCreationOptions.LongRunning);
            //System.Threading.Thread thread = new System.Threading.Thread(() => LogBase(loggingLevel, logInfo, message));
            //thread.Start();
            //task = null;

            return logInfo;
        }

        public static LogInfo LogResponse(HttpResponseMessage response, LogInfo logInfoRequest, Task task)
        {
            if (!LogType_RESPONSE_Enabled)
            {
                return null;
            }

            var logInfo = logInfoRequest ?? new LogInfo();
            LoggingLevel loggingLevel = LoggingLevel.Info;
            logInfo.LogType = "RESPONSE";
            
            try
            {
                // Get Response
                var apiResponse = new ApiResponse();
                string responseBody = "";
                if (EnableLoggingBodyMessage)
                {
                    if (response.Content != null)
                    {
                        try
                        {
                            responseBody = response.Content.ReadAsStringAsync().Result ?? "[n/a]";
                            if (TruncateContent && responseBody.Length > MaxBodyLength)
                                responseBody = string.Format("{0}...", responseBody.Substring(0, MaxBodyLength - 3));
                            if (responseBody.IndexOf("password", StringComparison.InvariantCultureIgnoreCase) != -1 ||
                                responseBody.IndexOf("pwd", StringComparison.InvariantCultureIgnoreCase) != -1)
                                responseBody = "[redacted]";
                        }
                        catch { }
                    }
                }
                response.TryGetContentValue<ApiResponse>(out apiResponse);

                // LogInfo
                logInfo.Response_Date = DateTime.Now;

                logInfo.Response_Success = apiResponse != null ? (bool?)apiResponse.Success : null;
                logInfo.Response_ResultCode = apiResponse != null ? apiResponse.ResultCode : null;
                logInfo.Response_ResultMessage = apiResponse != null ? apiResponse.ResultMessage : null;
                logInfo.Response_ExceptionMessage = apiResponse != null ? apiResponse.ExceptionMessage : null;
                logInfo.Response_ValidationResultSummary = apiResponse != null ? apiResponse.GetValidationResultSummaryInfoDetails() : null;
                logInfo.Response_MessageId = GetMessageId(apiResponse);
                logInfo.Response_Body = responseBody;

                logInfo.Response_HttpIsSuccessStatusCode = response.IsSuccessStatusCode;
                logInfo.Response_HttpStatusCode = string.Format("{0} - {1}", (int)response.StatusCode, response.StatusCode.ToString());
                logInfo.Response_ContentType = response.Content != null && response.Content.Headers.ContentType != null ? response.Content.Headers.ContentType.ToString() : null;
                logInfo.Response_ContentLength = response.Content != null ? response.Content.Headers.ContentLength : null;

                logInfo.Response_IsAsync = apiResponse != null ? (bool?)apiResponse.IsAsync : null;
                logInfo.Response_Version = apiResponse != null ? apiResponse.Version : null;

                if (!response.IsSuccessStatusCode)
                {
                    logInfo.Response_Success = false;
                    logInfo.Response_ResultMessage = string.Format("Error: {0} - {1} - {2}", (int)response.StatusCode, response.StatusCode.ToString(), response.ReasonPhrase);
                }

                logInfo.MsgProvider = GetMsgProvider();
                logInfo.AuthCacheUsed = GetAuthCacheUsed();

                if (logInfo.Response_Success.HasValue && logInfo.Response_Success.Value)
                    loggingLevel = LoggingLevel.Info;
                else if (logInfo.Response_Success.HasValue && !logInfo.Response_Success.Value)
                    loggingLevel = LoggingLevel.Error;
                else
                    loggingLevel = LoggingLevel.Warning;
            }
            catch (Exception ex)
            {
                loggingLevel = LoggingLevel.Error;
                logInfo.LogException = ex.ToString();
            }

            var message = logInfo.LogType;

            if (task != null)
            {
                task.ContinueWith((t) => { LogBase(loggingLevel, logInfo, message); }, TaskContinuationOptions.LongRunning);
            }
            else
            {
                Task.Factory.StartNew(() => { LogBase(loggingLevel, logInfo, message); }, TaskCreationOptions.LongRunning);
            }
            //System.Threading.Thread thread = new System.Threading.Thread(() => LogBase(loggingLevel, logInfo, message));
            //thread.Start();

            return logInfo;
        }

        public static LogInfo LogAppError(HttpContext httpContext, Exception exception)
        {
            if (!LogType_APPLICATIONERROR_Enabled)
            {
                return null;
            }

            var request = httpContext.Request;
            var response = httpContext.Response;

            var logInfo = new LogInfo();
            LoggingLevel loggingLevel = LoggingLevel.Warning;
            logInfo.LogType = "APPLICATIONERROR";
            
            try
            {
                // Get Request
                ApiRequest apiRequest = null;
                try
                {
                    apiRequest = new ApiRequest(request);
                }
                catch { }
                string requestBody = "";

                string controllerName = "";
                string actionName = "";
                var routeData = request.RequestContext.RouteData;
                if (routeData != null)
                {
                    controllerName = routeData.Values.Where(x => x.Key == "controller").Select(x => x.Value.ToString()).FirstOrDefault();
                    actionName = routeData.Values.Where(x => x.Key == "action").Select(x => x.Value.ToString()).FirstOrDefault();
                }

                // LogInfo
                logInfo.Request_Date = DateTime.Now;

                logInfo.Request_RequestUri = request.Url.ToString();
                logInfo.Request_Controller = controllerName;
                logInfo.Request_Action = actionName;
                logInfo.Request_Method = request.HttpMethod;
                logInfo.Request_QueryString = string.Join("&", request.QueryString.AllKeys);
                logInfo.Request_Body = requestBody;
                logInfo.Request_ContextUsername = apiRequest != null ? apiRequest.ContextUsername : null;
                logInfo.Request_CompanyCode = apiRequest != null ? apiRequest.CompanyCode : null;

                logInfo.Request_ContentType = request.ContentType;
                logInfo.Request_ContentLength = request.ContentLength;
                //logInfo.Request_Headers = GetRequestHeaderInfo(httpRequest.Headers);
                logInfo.Request_IsAsync = apiRequest != null ? (bool?)apiRequest.IsAsync : null;
                logInfo.Request_ClientIP = apiRequest != null ? apiRequest.ClientIP : null;
                logInfo.Request_AppName = apiRequest != null ? apiRequest.AppName : null;
                logInfo.Request_SessionID = apiRequest != null ? apiRequest.SessionID : null;
                logInfo.Request_RequestID = apiRequest != null ? apiRequest.RequestID : null;
                logInfo.Request_Version = apiRequest != null ? apiRequest.Version : null;

                logInfo.ServerIp = LocalIPAddress;

                // LogInfo Response
                var apiResponse = new ApiResponse();
                string responseBody = exception.Message;

                logInfo.Response_Date = DateTime.Now;

                logInfo.Response_Success = false;
                logInfo.Response_ResultCode = apiResponse != null ? apiResponse.ResultCode : null;
                logInfo.Response_ResultMessage = exception.Message;
                logInfo.Response_ExceptionMessage = exception.ToString();
                logInfo.Response_ValidationResultSummary = apiResponse != null ? apiResponse.GetValidationResultSummaryInfoDetails() : null;
                logInfo.Response_MessageId = GetMessageId(apiResponse);
                logInfo.Response_Body = responseBody;
                
                logInfo.Response_HttpIsSuccessStatusCode = false;
                logInfo.Response_HttpStatusCode = string.Format("{0} - {1}", (int)response.StatusCode, response.StatusCode.ToString());
                //logInfo.Response_HttpReasonPhrase = response.ReasonPhrase;
                logInfo.Response_ContentType = response.ContentType;
                //logInfo.Response_ContentLength = ;

                logInfo.Response_IsAsync = apiResponse != null ? (bool?)apiResponse.IsAsync : null;
                logInfo.Response_Version = apiResponse != null ? apiResponse.Version : null;

            }
            catch (Exception ex)
            {
                loggingLevel = LoggingLevel.Error;
                logInfo.LogException = ex.ToString();
            }

            var message = logInfo.LogType;

            Task.Factory.StartNew(() => { LogBase(loggingLevel, logInfo, message); }, TaskCreationOptions.LongRunning);
            //System.Threading.Thread thread = new System.Threading.Thread(() => LogBase(loggingLevel, logInfo, message));
            //thread.Start();

            return logInfo;
        }

        private static void LogBase(LoggingLevel loggingLevel, LogInfo logInfo, string message)
        {
            if (ShouldLog(loggingLevel))
                WriteLogToDB(loggingLevel, logInfo, message);
        }

        private static void WriteLogToDB(LoggingLevel loggingLevel, LogInfo logInfo, string message)
        {
            try
            {
                using (var connection = new System.Data.SqlClient.SqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (var command = connection.CreateCommand())
                    {
                        var query = "INSERT INTO WebApiLog (LogDate,   thread,  LogLevel,   Logger,  Message,  LogException,  LogType,  Request_Date,  Request_RequestUri,  Request_Controller,  Request_Action,  Request_Method,  Request_QueryString,  Request_ContextUsername,  Request_ImpersonationLogin, Request_CompanyCode,  Request_Body,  Response_Date,  Response_Success,  Response_ResultCode,  Response_ResultMessage,  Response_ExceptionMessage,  Response_ValidationResultSummary,  Response_MessageId,  Response_Body,  Response_HttpStatusCode,  Response_HttpIsSuccessStatusCode,  Response_ContentType,  Response_ContentLength,  Request_ContentType,  Request_ContentLength,  Request_Headers,  Request_IsAsync,  Request_ClientIP,  Request_AppName,  Request_SessionID,  Request_RequestID,  Request_Version,  Response_Version,  ServerIp, IsDebug, MsgProvider, Response_IsAsync, Request_CompanyID, AuthCacheUsed, AuthProvider, AuthProviderLogin) ";
                        query += "VALUES(@log_date, @thread, @log_level, @logger, @message, @LogException, @LogType, @Request_Date, @Request_RequestUri, @Request_Controller, @Request_Action, @Request_Method, @Request_QueryString, @Request_ContextUsername, @Request_ImpersonationLogin, @Request_CompanyCode, @Request_Body, @Response_Date, @Response_Success, @Response_ResultCode, @Response_ResultMessage, @Response_ExceptionMessage, @Response_ValidationResultSummary, @Response_MessageId, @Response_Body, @Response_HttpStatusCode, @Response_HttpIsSuccessStatusCode, @Response_ContentType, @Response_ContentLength, @Request_ContentType, @Request_ContentLength, @Request_Headers, @Request_IsAsync, @Request_ClientIP, @Request_AppName, @Request_SessionID, @Request_RequestID, @Request_Version, @Response_Version, @ServerIp, @IsDebug, @MsgProvider, @Response_IsAsync, @Request_CompanyID, @AuthCacheUsed, @AuthProvider, @AuthProviderLogin)";
                        command.CommandText = query;

                        command.Parameters.AddParameter("@log_date", DateTime.Now);
                        command.Parameters.AddParameter("@thread", System.Threading.Thread.CurrentThread.ManagedThreadId);
                        command.Parameters.AddParameter("@log_level", loggingLevel.ToStringEx().ToUpper());
                        command.Parameters.AddParameter("@logger", "Aruba.Log.Logger");
                        command.Parameters.AddParameter("@message", message);
                        command.Parameters.AddParameter("@LogException", logInfo.LogException);
                        command.Parameters.AddParameter("@LogType", logInfo.LogType);
                        command.Parameters.AddParameter("@Request_Date", logInfo.Request_Date);
                        command.Parameters.AddParameter("@Request_RequestUri", logInfo.Request_RequestUri);
                        command.Parameters.AddParameter("@Request_Controller", logInfo.Request_Controller);
                        command.Parameters.AddParameter("@Request_Action", logInfo.Request_Action);
                        command.Parameters.AddParameter("@Request_Method", logInfo.Request_Method);
                        command.Parameters.AddParameter("@Request_QueryString", logInfo.Request_QueryString);
                        command.Parameters.AddParameter("@Request_ContextUsername", logInfo.Request_ContextUsername);
                        command.Parameters.AddParameter("@Request_ImpersonationLogin", logInfo.Request_ImpersonationLogin);
                        command.Parameters.AddParameter("@Request_CompanyCode", logInfo.Request_CompanyCode);
                        command.Parameters.AddParameter("@Request_Body", logInfo.Request_Body);
                        command.Parameters.AddParameter("@Response_Date", logInfo.Response_Date);
                        command.Parameters.AddParameter("@Response_Success", logInfo.Response_Success);
                        command.Parameters.AddParameter("@Response_ResultCode", logInfo.Response_ResultCode);
                        command.Parameters.AddParameter("@Response_ResultMessage", logInfo.Response_ResultMessage);
                        command.Parameters.AddParameter("@Response_ExceptionMessage", logInfo.Response_ExceptionMessage);
                        command.Parameters.AddParameter("@Response_ValidationResultSummary", logInfo.Response_ValidationResultSummary);
                        command.Parameters.AddParameter("@Response_MessageId", logInfo.Response_MessageId);
                        command.Parameters.AddParameter("@Response_Body", logInfo.Response_Body);
                        command.Parameters.AddParameter("@Response_HttpStatusCode", logInfo.Response_HttpStatusCode);
                        command.Parameters.AddParameter("@Response_HttpIsSuccessStatusCode", logInfo.Response_HttpIsSuccessStatusCode);
                        command.Parameters.AddParameter("@Response_ContentType", logInfo.Response_ContentType);
                        command.Parameters.AddParameter("@Response_ContentLength", logInfo.Response_ContentLength);
                        command.Parameters.AddParameter("@Request_ContentType", logInfo.Request_ContentType);
                        command.Parameters.AddParameter("@Request_ContentLength", logInfo.Request_ContentLength);
                        command.Parameters.AddParameter("@Request_Headers", logInfo.Request_Headers);
                        command.Parameters.AddParameter("@Request_IsAsync", logInfo.Request_IsAsync);
                        command.Parameters.AddParameter("@Request_ClientIP", logInfo.Request_ClientIP);
                        command.Parameters.AddParameter("@Request_AppName", logInfo.Request_AppName);
                        command.Parameters.AddParameter("@Request_SessionID", logInfo.Request_SessionID);
                        command.Parameters.AddParameter("@Request_RequestID", logInfo.Request_RequestID);
                        command.Parameters.AddParameter("@Request_Version", logInfo.Request_Version);
                        command.Parameters.AddParameter("@Response_Version", logInfo.Response_Version);
                        command.Parameters.AddParameter("@ServerIp", logInfo.ServerIp);
                        command.Parameters.AddParameter("@IsDebug", logInfo.IsDebug);
                        command.Parameters.AddParameter("@MsgProvider", logInfo.MsgProvider);
                        command.Parameters.AddParameter("@Response_IsAsync", logInfo.Response_IsAsync);
                        command.Parameters.AddParameter("@Request_CompanyID", logInfo.Request_CompanyID);
                        command.Parameters.AddParameter("@AuthCacheUsed", logInfo.AuthCacheUsed);
                        command.Parameters.AddParameter("@AuthProvider", logInfo.AuthProvider);
                        command.Parameters.AddParameter("@AuthProviderLogin", logInfo.AuthProviderLogin);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch
            { }
        }

        private static void AddParameter(this SqlParameterCollection parameters, string name, object value)
        {
            if (value != null)
                parameters.AddWithValue(name, value);
            else
                parameters.AddWithValue(name, DBNull.Value);
        }

        private static string GetMsgProvider()
        {
            try
            {
                if (HttpContext.Current != null && HttpContext.Current.Items.Contains(HttpContextKeys_MSGPROVIDER))
                {
                    return HttpContext.Current.Items[HttpContextKeys_MSGPROVIDER].ToStringEx();
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        private static int? GetMessageId(ApiResponse apiResponse)
        {
            try
            {
                if (apiResponse != null && apiResponse.MessageId.HasValue)
                    return apiResponse.MessageId;

                if (HttpContext.Current != null && HttpContext.Current.Items.Contains(HttpContextKeys_MESSAGEID))
                {
                    return HttpContext.Current.Items[HttpContextKeys_MESSAGEID].ToIntNull();
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        private static string GetRequestHeaderInfo(HttpRequestHeaders httpRequestHeaders)
        {
            if (httpRequestHeaders == null)
                return null;
            StringBuilder sb = new StringBuilder();
            foreach (var item in httpRequestHeaders)
            {
                IEnumerable<string> values;
                if (sb.Length > 0)
                    sb.Append(", ");
                if (httpRequestHeaders.TryGetValues(item.Key, out values))
                    sb.Append(string.Format("{0}: {1}", item.Key, values.FirstOrDefault()));
                else
                    sb.Append(string.Format("{0}: {1}", item.Key, ""));
            }
            return sb.ToString();
        }
        
        private static string GetLocalIPAddress()
        {
            IPHostEntry host;
            string localIP = "";
            host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    localIP = ip.ToString();
                    break;
                }
            }
            return localIP;
        }
        
        private static bool GetAuthCacheUsed()
        {
            try
            {   
                if (HttpContext.Current != null && HttpContext.Current.Items.Contains(HttpContextKeys_AUTHCACHEUSED))
                {
                    return HttpContext.Current.Items[HttpContextKeys_AUTHCACHEUSED].ToBool();
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        private static bool ShouldLog(LoggingLevel loggingLevel)
        {
            switch (loggingLevel)
            {
                case LoggingLevel.Debug:
                case LoggingLevel.Info:
                    return LogLevel_INFO_Enabled;
                case LoggingLevel.Warning:
                case LoggingLevel.Error:
                case LoggingLevel.Fatal:
                    return LogLevel_ERROR_Enabled;
                default:
                    return false;
            }
        }

    }
}
