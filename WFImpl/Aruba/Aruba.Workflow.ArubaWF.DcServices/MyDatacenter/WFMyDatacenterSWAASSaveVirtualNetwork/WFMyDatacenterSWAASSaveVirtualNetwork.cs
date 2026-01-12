using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{

    public class WFMyDatacenterSWAASSaveVirtualNetwork : WorkflowBase<MyDatacenterSWAASPostVirtualNetwork, ReadModel.SDN.PostSwaasVirtualNetworkResponse, NullWorkflowOperationValidator<MyDatacenterSWAASPostVirtualNetwork>>
    {
        
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFMyDatacenterSWAASSaveVirtualNetwork(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPMyDatacenterSWAASSaveVirtualNetwork(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            //throw new NotImplementedException();
        }
    }
}
