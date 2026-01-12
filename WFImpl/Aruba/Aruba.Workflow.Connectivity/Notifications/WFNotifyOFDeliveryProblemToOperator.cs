using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFNotifyOFDeliveryProblemToOperator : WorkflowBase<DTO.OFDeliveryProblemOperatorNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.OFDeliveryProblemOperatorNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFNotifyOFDeliveryProblemToOperator(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.OFDeliveryProblemOperatorNotification operationParameter = Parameter;

            steps.Add(new OPNotifyOFDeliveryProblemToOperator(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}