using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFRequestFiberStaticIpv6Activation : WorkflowBase<DTO.FiberStaticIpv6ActivationRequest, ReadModel.FiberStaticIpRequestResult, WFRequestFiberStaticIpv6ActivationValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFRequestFiberStaticIpv6Activation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberStaticIpv6ActivationRequest operationParameter = Parameter;

            steps.Add(new OPRequestFiberStaticIpv6Activation(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}