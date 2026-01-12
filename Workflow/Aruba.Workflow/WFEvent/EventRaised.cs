using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.WFEvent
{
    public class EventRaised
    {
        public int? EventRaisedID { get; set; }
        public string EventName { get; set; }
        public int MessageID { get; set; }
        public bool IsProcessed { get; set; }
        public bool IsProcessing { get; set; }
        public string CompanyCode { get; set; }
        public string BrandCode { get; set; }
        public string UserName { get; set; }
        public string Controller { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Action { get; set; }
        public string AppName { get; set; }
        public string ClientIP { get; set; }
        public string RequestID { get; set; }
        public string SessionID { get; set; }
        public string Version { get; set; }
        public bool HasError { get; set; }
        public string Error { get; set; }
    }
}
