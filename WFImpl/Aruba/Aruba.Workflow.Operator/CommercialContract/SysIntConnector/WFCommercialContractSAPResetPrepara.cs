using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class WFCommercialContractSAPResetPrepara : WorkflowBase<DTO.CommercialContractSAPResetPreparaRequest, bool, NullWorkflowOperationValidator<DTO.CommercialContractSAPResetPreparaRequest>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFCommercialContractSAPResetPrepara(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCommercialContractSAPResetPrepara(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
