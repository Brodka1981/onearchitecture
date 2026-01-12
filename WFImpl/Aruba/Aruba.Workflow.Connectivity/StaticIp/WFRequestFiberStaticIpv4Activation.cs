using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFRequestFiberStaticIpv4Activation : WorkflowBase<DTO.FiberStaticIpv4ActivationRequest, ReadModel.FiberStaticIpRequestResult, WFRequestFiberStaticIpv4ActivationValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFRequestFiberStaticIpv4Activation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberStaticIpv4ActivationRequest operationParameter = Parameter;

            steps.Add(new OPRequestFiberStaticIpv4Activation(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override void ExecuteNextWorkflowAsync()
        {
            if (Parameter.IsCustomerRequest && Parameter.ContractSignatures != null && Parameter.ContractSignatures.Count > 0)
            {
                DTO.CustomerLegalContractSignature customerLegalContractSignature = new DTO.CustomerLegalContractSignature
                {
                    CompanyCode = UserContext.CompanyCode,
                    IdAnagrafica = UserContext.IDAnagraficaTechnorail.Value,
                    IdLogin = UserContext.IDLoginTechnorail.Value,
                    ContractSignatures = Parameter.ContractSignatures
                };
                ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFLegalContract.WFSetLegalContract", customerLegalContractSignature);
            }
        }
    }
}