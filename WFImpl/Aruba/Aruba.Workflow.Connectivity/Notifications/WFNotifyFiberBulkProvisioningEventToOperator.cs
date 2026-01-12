using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFNotifyFiberBulkProvisioningEventToOperator : WorkflowBase<DTO.FiberServiceBulkProvisioningEventOperatorNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberServiceBulkProvisioningEventOperatorNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFNotifyFiberBulkProvisioningEventToOperator(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberServiceBulkProvisioningEventOperatorNotification operationParameter = Parameter;

            steps.Add(new OPNotifyFiberBulkProvisioningEventToOperator(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
