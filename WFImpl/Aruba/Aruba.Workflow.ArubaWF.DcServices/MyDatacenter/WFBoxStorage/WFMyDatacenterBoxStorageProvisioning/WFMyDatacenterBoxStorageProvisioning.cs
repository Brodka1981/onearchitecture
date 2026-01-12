using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class WFMyDatacenterBoxStorageProvisioning : WorkflowBase<DTO.MyDatacenterBoxStorageProvisioningParameter, ReadModel.MyDatacenterBoxStorageProvisioningResult, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageProvisioningParameter>>
    {
        public WFMyDatacenterBoxStorageProvisioning(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPMyDatacenterBoxStorageProvisioning(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

    }
}
