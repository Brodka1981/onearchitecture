using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class WFConservationRemediationRequestChangeDataNoAuth : WorkflowBase<int, bool, NullWorkflowOperationValidator<int>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFConservationRemediationRequestChangeDataNoAuth(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPConservationRemediationRequestChangeDataNoAuth(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }



        public override void ExecuteNextWorkflowAsync()
        {

        }

    }
}
