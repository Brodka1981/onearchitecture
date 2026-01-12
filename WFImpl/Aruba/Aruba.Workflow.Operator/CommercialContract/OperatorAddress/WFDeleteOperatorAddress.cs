using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class WFDeleteOperatorAddress : WorkflowBase<DTO.DeleteOperatorAddressRequest, ReadModel.CommercialContractNullWorkflowResult, NullWorkflowOperationValidator<DTO.DeleteOperatorAddressRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFDeleteOperatorAddress(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPDeleteOperatorAddress(operationPar));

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
