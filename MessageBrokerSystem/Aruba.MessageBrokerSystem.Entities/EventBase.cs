using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Entities
{
    public interface IEventBase
    {
        string EventName { get; set; }
        string CompanyCode { get; set; }
        string BrandCode { get; set; }
        string UserName { get; set; }
        object EventData { get; set; }

        T GetEventData<T>() where T : class;
    }

    public class EventBase : IEventBase
    {
        public string EventName { get; set; }
        public string CompanyCode { get; set; }
        public string BrandCode { get; set; }
        public string UserName { get; set; }
        public object EventData { get; set; }
        public bool IsAsync { get; set; }
        public bool? IsVolatile { get; set; }

        public T GetEventData<T>() where T : class
        {
            return EventData as T;
        }
    }

    public class EventResultInfo
    {
        public List<EventResultWorkflowInfo> EventResultWorkflowInfos { get; set; }
    }

    public class EventResultWorkflowInfo
    {
        public string WorkflowName { get; set; }
        public MessageBrokerResponse MessageBrokerResponse { get; set; }
    }
}
