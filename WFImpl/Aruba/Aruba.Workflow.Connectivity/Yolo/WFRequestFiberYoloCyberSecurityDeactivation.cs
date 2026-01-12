using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFRequestFiberYoloCyberSecurityDeactivation : WorkflowBase<DTO.FiberYoloCyberSecurityDeactivationRequest, ReadModel.FiberYoloServiceRequestResult, WFRequestFiberYoloCyberSecurityDeactivationValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFRequestFiberYoloCyberSecurityDeactivation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberYoloCyberSecurityDeactivationRequest operationParameter = Parameter;

            steps.Add(new OPRequestFiberYoloCyberSecurityDeactivation(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}