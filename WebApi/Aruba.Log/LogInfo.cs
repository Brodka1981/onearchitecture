using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Log
{
    public class LogInfo
    {
        public string LogType { get; set; }

        public DateTime? Request_Date { get; set; }
        public string Request_RequestUri { get; set; }
        public string Request_Controller { get; set; }
        public string Request_Action { get; set; }
        public string Request_Method { get; set; }
        public string Request_QueryString { get; set; }
        public string Request_ContextUsername { get; set; }
        public string Request_ImpersonationLogin { get; set; }
        public string AuthProvider { get; set; }
        public string AuthProviderLogin { get; set; }

        public int? Request_CompanyID { get; set; }
        public string Request_CompanyCode { get; set; }
        public string Request_Body { get; set; }

        public DateTime? Response_Date { get; set; }
        public bool? Response_Success { get; set; }
        public string Response_ResultCode { get; set; }
        public string Response_ResultMessage { get; set; }
        public string Response_ExceptionMessage { get; set; }
        public string Response_ValidationResultSummary { get; set; }
        public int? Response_MessageId { get; set; }
        public string Response_Body { get; set; }

        public string Response_HttpStatusCode { get; set; }
        public bool? Response_HttpIsSuccessStatusCode { get; set; }
        public string Response_ContentType { get; set; }
        public long? Response_ContentLength { get; set; }

        public string Request_ContentType { get; set; }
        public long? Request_ContentLength { get; set; }
        public string Request_Headers { get; set; }
        public bool? Request_IsAsync { get; set; }
        public string Request_ClientIP { get; set; }
        public string Request_AppName { get; set; }
        public string Request_SessionID { get; set; }
        public string Request_RequestID { get; set; }
        public string Request_Version { get; set; }

        public bool? Response_IsAsync { get; set; }
        public string Response_Version { get; set; }

        public string ServerIp { get; set; }
        public string MsgProvider { get; set; }
        public bool? AuthCacheUsed { get; set; }

        public string LogException { get; set; }
        public bool IsDebug { get; set; }

        public LogInfo Copy()
        {
            var logInfo = new LogInfo();

            logInfo.LogType = LogType;

            logInfo.Request_Date = Request_Date;
            logInfo.Request_RequestUri = Request_RequestUri;
            logInfo.Request_Controller = Request_Controller;
            logInfo.Request_Action = Request_Action;
            logInfo.Request_Method = Request_Method;
            logInfo.Request_QueryString = Request_QueryString;
            logInfo.Request_ContextUsername = Request_ContextUsername;
            logInfo.Request_ImpersonationLogin = Request_ImpersonationLogin;
            logInfo.Request_CompanyID = Request_CompanyID;
            logInfo.Request_CompanyCode = Request_CompanyCode;
            logInfo.Request_Body = Request_Body;

            logInfo.Response_Date = Response_Date;
            logInfo.Response_Success = Response_Success;
            logInfo.Response_ResultCode = Response_ResultCode;
            logInfo.Response_ResultMessage = Response_ResultMessage;
            logInfo.Response_ExceptionMessage = Response_ExceptionMessage;
            logInfo.Response_ValidationResultSummary = Response_ValidationResultSummary;
            logInfo.Response_MessageId = Response_MessageId;
            logInfo.Response_Body = Response_Body;

            logInfo.Response_HttpStatusCode = Response_HttpStatusCode;
            logInfo.Response_HttpIsSuccessStatusCode = Response_HttpIsSuccessStatusCode;
            logInfo.Response_ContentType = Response_ContentType;
            logInfo.Response_ContentLength = Response_ContentLength;

            logInfo.Request_ContentType = Request_ContentType;
            logInfo.Request_ContentLength = Request_ContentLength;
            logInfo.Request_Headers = Request_Headers;
            logInfo.Request_IsAsync = Request_IsAsync;
            logInfo.Request_ClientIP = Request_ClientIP;
            logInfo.Request_AppName = Request_AppName;
            logInfo.Request_SessionID = Request_SessionID;
            logInfo.Request_RequestID = Request_RequestID;
            logInfo.Request_Version = Request_Version;

            logInfo.Response_IsAsync = Response_IsAsync;
            logInfo.Response_Version = Response_Version;

            logInfo.ServerIp = ServerIp;
            logInfo.MsgProvider = MsgProvider;
            logInfo.AuthCacheUsed = AuthCacheUsed;

            logInfo.LogException = LogException;
            logInfo.IsDebug = IsDebug;

            return logInfo;
        }
    }
}
