using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class WFSetContractAutoRenew : WorkflowBase<DTO.CommercialContractAutomaticRenewal, bool, NullWorkflowOperationValidator<DTO.CommercialContractAutomaticRenewal>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFSetContractAutoRenew(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSetContractAutoRenew(Parameter));
            return steps;
        }

        private void SendCancellationEmailToCustomer()
        {
            if (Parameter.SendMailToCustomer.GetValueOrDefault())
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFSendContractCancelAutoRenewToCustomer",
                    new DTO.CommercialContractCancelAutomaticRenewalMailCustomer
                    {
                        ContractId = Parameter.ContractId.Value
                    });
            }
        }

        private void SendCancellationEmailToSellers()
        {
            if (Parameter.SendMailToSellers.GetValueOrDefault())
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFSendContractCancelAutoRenewToSeller",
                    new DTO.CommercialContractCancelAutomaticRenewalMailSeller
                    {
                        ContractId = Parameter.ContractId.Value
                    });
            }
        }

        public override void ExecuteNextWorkflowAsync()
        {
            var isAutomaticRenewalEnabled = GetResult();
            if (Parameter.ContractId.HasValue && !isAutomaticRenewalEnabled)
            {
                //Disabilitato vedi confluence Contratti Commerciali - Interfaccia SysInt
                //SendCancellationEmailToCustomer();
                SendCancellationEmailToSellers();
            }
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}