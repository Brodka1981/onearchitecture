using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.WFEvent
{
    public class EventWorkflowTask
    {
        public EventSubscriber EventSubscriber { get; set; }
        public IWorkflowBase ParentWorkflow { get; set; }
        private Task Task { get; set; }
        public MessageBrokerResponse MessageBrokerResponse { get; set; }

        public EventWorkflowTask(EventSubscriber eventSubscriber, IWorkflowBase parentWorkflow)
        {
            EventSubscriber = eventSubscriber;
            ParentWorkflow = parentWorkflow;
        }

        public void Run(EventBase eventBase)
        {
            Task = Task.Factory.StartNew(() => { MessageBrokerResponse = ParentWorkflow.ExecuteWorkflow(EventSubscriber.WorkflowClassAssembly, EventSubscriber.WorkflowClassName, eventBase.EventData, eventBase.IsAsync, eventBase.IsVolatile); }, TaskCreationOptions.LongRunning);
        }

        public void Join()
        {
            if (Task != null)
                Task.Wait();
        }
    }
}
