using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class WFCommercialContractFromSAPSetRetryExecution : WorkflowBase<DTO.CommercialContractFromSAPSetRetryExecutionRequest, bool, NullWorkflowOperationValidator<DTO.CommercialContractFromSAPSetRetryExecutionRequest>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFCommercialContractFromSAPSetRetryExecution(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCommercialContractFromSAPSetRetryExecution(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}