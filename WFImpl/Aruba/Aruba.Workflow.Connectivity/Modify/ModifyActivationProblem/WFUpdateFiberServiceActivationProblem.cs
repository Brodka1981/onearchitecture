using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFUpdateFiberServiceActivationProblem : WorkflowBase<Business.DTO.FiberServiceActivationProblemRequest, bool, NullWorkflowOperationValidator<Business.DTO.FiberServiceActivationProblemRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPModifyFiberServiceActivationProblem(Parameter));

            return steps;
        }
        public WFUpdateFiberServiceActivationProblem(MessageBrokerRequest message) : base(message) { }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
