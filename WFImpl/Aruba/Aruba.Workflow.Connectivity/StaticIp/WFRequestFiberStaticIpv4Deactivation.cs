using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFRequestFiberStaticIpv4Deactivation : WorkflowBase<DTO.FiberStaticIpv4DeactivationRequest, ReadModel.FiberStaticIpRequestResult, WFRequestFiberStaticIpv4DeactivationValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFRequestFiberStaticIpv4Deactivation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberStaticIpv4DeactivationRequest operationParameter = Parameter;

            steps.Add(new OPRequestFiberStaticIpv4Deactivation(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}