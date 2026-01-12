using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessOrdersProvisioning : WorkflowBase<DTO.ProcessConnectivityOrdersProvisioningParameter, ReadModel.ProcessConnectivityOrdersProvisioningResult, NullWorkflowOperationValidator<DTO.ProcessConnectivityOrdersProvisioningParameter>>
    {        
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessOrdersProvisioning(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            var operationPar = Parameter;
            
            steps.Add(new OFProcessOrdersProvisioning(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }

    }
}