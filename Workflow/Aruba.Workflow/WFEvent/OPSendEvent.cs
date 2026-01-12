using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.WFEvent
{
    public class OPSendEvent : OperationBase<EventBase, EventResultInfo, NullWorkflowOperationValidator<EventBase>>
    {
        public override bool CanReverse
        {
            get { return false; }
        }

        public override bool CanRetry
        {
            get { return true; }
        }

        public OPSendEvent(EventBase parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new EventResultInfo();
            Result.EventResultWorkflowInfos = new List<EventResultWorkflowInfo>();

            if (ParentWorkflow == null)
            {
                throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SENDEVENT, "ParentWorkflow is null");
            }

            EventRaised eventRaised = null;
            try
            {
                // 1 - Insert Event Raised
                eventRaised = new EventRaised();
                eventRaised.EventName = Parameter.EventName;
                eventRaised.MessageID = ParentWorkflow.Message.MessageId.Value;
                eventRaised.IsProcessed = false;
                eventRaised.IsProcessing = true;
                eventRaised.CompanyCode = Parameter.CompanyCode;
                eventRaised.BrandCode = Parameter.BrandCode;
                eventRaised.UserName = Parameter.UserName;
                eventRaised.Controller = ParentWorkflow.Message.Controller;
                eventRaised.Action = ParentWorkflow.Message.Action;
                eventRaised.StartDate = DateTime.Now;
                eventRaised.AppName = ParentWorkflow.Message.AppName;
                eventRaised.ClientIP = ParentWorkflow.Message.ClientIP;
                eventRaised.RequestID = ParentWorkflow.Message.RequestID;
                eventRaised.SessionID = ParentWorkflow.Message.SessionID;
                eventRaised.Version = ParentWorkflow.Message.Version;
                var eventRaisedID = EventDal.InsertEventRaised(eventRaised);
                eventRaised.EventRaisedID = eventRaisedID;

                // 2 - Get Workflows associate with Event
                var eventSubscribers = EventDal.GetEventSubscribers(eventRaisedID.Value);

                // 3 - Call Workflows in parallel
                var eventWorkflowTasks = new List<EventWorkflowTask>();
                foreach (var eventSubscriber in eventSubscribers)
                {
                    var eventWorkflowTask = new EventWorkflowTask(eventSubscriber, ParentWorkflow);
                    eventWorkflowTask.Run(Parameter);

                    eventWorkflowTasks.Add(eventWorkflowTask);
                }
                eventWorkflowTasks.ForEach(t => t.Join());

                // Read result
                Result.EventResultWorkflowInfos = eventWorkflowTasks.Select(x => new EventResultWorkflowInfo() { WorkflowName = x.EventSubscriber.WorkflowClassName, MessageBrokerResponse = x.MessageBrokerResponse }).ToList();

                // 4 Update Event Raised
                eventRaised.IsProcessing = false;
                eventRaised.IsProcessed = true;
                eventRaised.HasError = false;
                eventRaised.EndDate = DateTime.Now;
                EventDal.UpdateEventRaised(eventRaised);
            }
            catch (WorkflowOperationException wex)
            {
                if (eventRaised != null && eventRaised.EventRaisedID.HasValue)
                {
                    // 4 Update Event Raised
                    eventRaised.IsProcessing = false;
                    eventRaised.IsProcessed = true;
                    eventRaised.HasError = true;
                    eventRaised.Error = wex.ToString();
                    eventRaised.EndDate = DateTime.Now;
                    EventDal.UpdateEventRaised(eventRaised);
                }

                throw wex;
            }
            catch (Exception ex)
            {
                if (eventRaised != null && eventRaised.EventRaisedID.HasValue)
                {
                    // 4 Update Event Raised
                    eventRaised.IsProcessing = false;
                    eventRaised.IsProcessed = true;
                    eventRaised.HasError = true;
                    eventRaised.Error = ex.ToString();
                    eventRaised.EndDate = DateTime.Now;
                    EventDal.UpdateEventRaised(eventRaised);
                }

                throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SENDEVENT, ex);
            }
        }

        public override void Reverse()
        {
            
        }
    }
}
