using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFiberRadiusProvisioning : WorkflowBase<DTO.ProcessFiberRadiusProvisioningParameter, ReadModel.ProcessFiberRadiusProvisioningResult, NullWorkflowOperationValidator<DTO.ProcessFiberRadiusProvisioningParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFiberRadiusProvisioning(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ProcessFiberRadiusProvisioningParameter operationParameter = Parameter;

            steps.Add(new OPProcessFiberRadiusProvisioning(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}