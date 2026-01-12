using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.WFEvent
{
    public class EventSubscriber
    {
        public string EventName { get; set; }
        public int SubscriberID { get; set; }
        public string CompanyCode { get; set; }
        public string BrandCode { get; set; }
        public string UserName { get; set; }
        public string WorkflowClassAssembly { get; set; }
        public string WorkflowClassName { get; set; }
    }
}
