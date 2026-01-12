using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFiberAcsProvisioning : WorkflowBase<DTO.ProcessFiberAcsProvisioningParameter, ReadModel.ProcessFiberAcsProvisioningResult, NullWorkflowOperationValidator<DTO.ProcessFiberAcsProvisioningParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFiberAcsProvisioning(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ProcessFiberAcsProvisioningParameter operationParameter = Parameter;

            steps.Add(new OPProcessFiberAcsProvisioning(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}