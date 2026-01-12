using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFUpdateFiberServiceSourceOrder : WorkflowBase<Business.DTO.FiberServiceSourceOrderRequest, bool, NullWorkflowOperationValidator<Business.DTO.FiberServiceSourceOrderRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPModifyFiberServiceSourceOrder(Parameter));

            return steps;
        }
        public WFUpdateFiberServiceSourceOrder(MessageBrokerRequest message) : base(message) { }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
