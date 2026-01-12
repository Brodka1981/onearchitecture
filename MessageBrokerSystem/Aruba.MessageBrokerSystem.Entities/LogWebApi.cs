using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Entities
{
    public class LogWebApi
    {
        public int LogId { get; set; }
	    public DateTime? LogDate { get; set; }
	    public string LogLevel { get; set; }
	    public string LogType { get; set; }
	
	    public DateTime? Request_Date { get; set; }
	    public string Request_RequestUri { get; set; }
	    public string Request_Controller { get; set; }
	    public string Request_Action { get; set; }
	    public string Request_Method { get; set; }
	    public string Request_QueryString { get; set; }
	    public string Request_Body { get; set; }
	    public string Request_ContextUsername { get; set; }
	    public string Request_CompanyCode { get; set; }
	    public string Request_ImpersonationLogin { get; set; }

        public string Request_ContentType { get; set; }
        public int? Request_ContentLength { get; set; }
        public string Request_Headers { get; set; }
        public bool? Request_IsAsync { get; set; }
        public string Request_ClientIP { get; set; }
        public string Request_AppName { get; set; }
        public string Request_SessionID { get; set; }
        public string Request_RequestID { get; set; }
        public string Request_Version { get; set; }


	    public DateTime? Response_Date { get; set; }
	    public bool? Response_Success { get; set; }
	    public string Response_ResultCode { get; set; }
	    public string Response_ResultMessage { get; set; }
	    public string Response_ExceptionMessage { get; set; }
	    public string Response_ValidationResultSummary { get; set; }
	    public int? Response_MessageId { get; set; }
	    
	    public string Response_Body { get; set; }
	    public bool? Response_HttpIsSuccessStatusCode { get; set; }
	    public string Response_HttpStatusCode { get; set; }
	    public string Response_ContentType { get; set; }
	    public int? Response_ContentLength { get; set; }

	    public bool? Response_IsAsync { get; set; }
	    public string Response_Version { get; set; }
	    
        public string ServerIp { get; set; }
	    public string LogException { get; set; }
        public bool? IsDebug { get; set; }
    }
}
