using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class WFToggleSmsTresholdAlert : WorkflowBase<DTO.ToggleSmsTresholdLimitAlert, bool, NullWorkflowOperationValidator<DTO.ToggleSmsTresholdLimitAlert>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFToggleSmsTresholdAlert(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPToggleSmsTresholdAlert(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
