using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFRequestFiberVoiceMultiChannelActivation : WorkflowBase<DTO.FiberServiceVoiceMultiChannelActivationRequest, ReadModel.FiberServiceVoiceMultiChannelRequestResult, WFRequestFiberVoiceMultiChannelActivationValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFRequestFiberVoiceMultiChannelActivation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberServiceVoiceMultiChannelActivationRequest operationParameter = Parameter;

            steps.Add(new OPRequestFiberVoiceMultiChannelActivation(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}