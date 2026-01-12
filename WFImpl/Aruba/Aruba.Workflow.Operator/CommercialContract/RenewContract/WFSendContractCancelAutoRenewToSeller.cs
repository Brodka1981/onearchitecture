using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class WFSendContractCancelAutoRenewToSeller : WorkflowBase<DTO.CommercialContractCancelAutomaticRenewalMailSeller, bool, NullWorkflowOperationValidator<DTO.CommercialContractCancelAutomaticRenewalMailSeller>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSendContractCancelAutoRenewToSeller(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSendContractCancelAutoRenewToSeller(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
