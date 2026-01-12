using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFRequestFiberVoiceMultiChannelDeactivation : WorkflowBase<DTO.FiberServiceVoiceMultiChannelDeactivationRequest, ReadModel.FiberServiceVoiceMultiChannelRequestResult, WFRequestFiberVoiceMultiChannelDeactivationValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFRequestFiberVoiceMultiChannelDeactivation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberServiceVoiceMultiChannelDeactivationRequest operationParameter = Parameter;

            steps.Add(new OPRequestFiberVoiceMultiChannelDeactivation(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}