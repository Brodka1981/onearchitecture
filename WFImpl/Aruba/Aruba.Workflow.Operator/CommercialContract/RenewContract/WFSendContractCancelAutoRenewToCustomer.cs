using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class WFSendContractCancelAutoRenewToCustomer : WorkflowBase<DTO.CommercialContractCancelAutomaticRenewalMailCustomer, bool, NullWorkflowOperationValidator<DTO.CommercialContractCancelAutomaticRenewalMailCustomer>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFSendContractCancelAutoRenewToCustomer(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSendContractCancelAutoRenewToCustomer(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
