using Aruba.Business.DTO;
using Aruba.Business.ReadModel.SDN;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{

    public class WFMyDatacenterSWAASDeleteVirtualNetwork : WorkflowBase<MyDatacenterSWAASDeleteVirtualNetworkParameter, DeleteSwaasVirtualNetworkResponse, NullWorkflowOperationValidator<MyDatacenterSWAASDeleteVirtualNetworkParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }
        public WFMyDatacenterSWAASDeleteVirtualNetwork(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPMyDatacenterSWAASDeleteVirtualNetwork(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
