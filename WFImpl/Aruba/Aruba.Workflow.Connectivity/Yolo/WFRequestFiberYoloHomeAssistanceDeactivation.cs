using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFRequestFiberYoloHomeAssistanceDeactivation : WorkflowBase<DTO.FiberYoloHomeAssistanceDeactivationRequest, ReadModel.FiberYoloServiceRequestResult, WFRequestFiberYoloHomeAssistanceDeactivationValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFRequestFiberYoloHomeAssistanceDeactivation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberYoloHomeAssistanceDeactivationRequest operationParameter = Parameter;

            steps.Add(new OPRequestFiberYoloHomeAssistanceDeactivation(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}