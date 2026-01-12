using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Infrastructure.Model.ReadModel.WebApiLog
{
    public class FailedWebAPIs
    {
        public int LogId { get; set; }
        public DateTime? LogDate { get; set; }
        public string LogLevel { get; set; }
        public DateTime? Request_Date { get; set; }
        public string Request_Controller { get; set; }
        public string Request_Action { get; set; }
        public string Request_Method { get; set; }
        public DateTime? Response_Date { get; set; }
        public bool? Response_Success { get; set; }
        public string Response_ResultCode { get; set; }
        public string Response_ResultMessage { get; set; }
        public string Request_RequestID { get; set; }
        public bool? Request_IsAsync { get; set; }
    }
}
