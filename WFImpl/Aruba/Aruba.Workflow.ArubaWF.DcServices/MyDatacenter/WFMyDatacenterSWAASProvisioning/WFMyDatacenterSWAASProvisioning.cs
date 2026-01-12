using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class WFMyDatacenterSWAASProvisioning : WorkflowBase<DTO.MyDatacenterSWAASProvisioningParameter, ReadModel.MyDatacenterSWAASProvisioningResult, NullWorkflowOperationValidator<DTO.MyDatacenterSWAASProvisioningParameter>>
    {
        public override bool CanReverse {
            get { return true; }
        }

        public override bool CanRetry {
            get { return true; }
        }

        public WFMyDatacenterSWAASProvisioning(MessageBrokerRequest message) : base(message) { }

        public override System.Collections.ObjectModel.ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPMyDatacenterSWAASProvisioning(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
