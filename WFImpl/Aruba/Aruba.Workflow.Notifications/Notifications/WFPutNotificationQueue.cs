using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Notifications.Notifications.Operations;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications
{

    class WFPutNotificationQueue
        : WorkflowBase<DTO.PutNotificationQueue,
                       RM.WFPutNotificationQueueResult,
                       NullWorkflowOperationValidator<DTO.PutNotificationQueue>>
    {
        public WFPutNotificationQueue(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPPutNotificationQueue(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override RM.WFPutNotificationQueueResult GetResult()
        {
            return GetStepOperation<OPPutNotificationQueue>().Result;
        }
    }
}
