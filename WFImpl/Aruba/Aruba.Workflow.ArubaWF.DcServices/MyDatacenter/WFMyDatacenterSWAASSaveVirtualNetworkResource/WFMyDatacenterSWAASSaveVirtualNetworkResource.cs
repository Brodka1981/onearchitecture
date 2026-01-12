using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{

    public class WFMyDatacenterSWAASSaveVirtualNetworkResource : WorkflowBase<MyDatacenterSWAASPostVirtualNetworkResource, ReadModel.SDN.PostSwaasVirtualNetworkResourceResponse, NullWorkflowOperationValidator<MyDatacenterSWAASPostVirtualNetworkResource>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }
        public WFMyDatacenterSWAASSaveVirtualNetworkResource(MessageBrokerRequest message) : base(message) { }
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPMyDatacenterSWAASSaveVirtualNetworkResource(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
