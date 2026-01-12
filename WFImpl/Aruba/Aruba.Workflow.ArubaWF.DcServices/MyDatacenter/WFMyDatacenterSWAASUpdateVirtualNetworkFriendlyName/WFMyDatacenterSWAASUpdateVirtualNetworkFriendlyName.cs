using Aruba.Business.DTO;
using Aruba.Business.ReadModel.SDN;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{

    public class WFMyDatacenterSWAASUpdateVirtualNetworkFriendlyName : WorkflowBase<MyDatacenterSWAASPutVirtualNetworkFriendlyName, PutSwaasVirtualNetworkFriendlyNameResponse, NullWorkflowOperationValidator<MyDatacenterSWAASPutVirtualNetworkFriendlyName>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }
        public WFMyDatacenterSWAASUpdateVirtualNetworkFriendlyName(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            var operationPar = Parameter;
            steps.Add(new OPMyDatacenterSWAASUpdateVirtualNetworkFriendlyName(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
