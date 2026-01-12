using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Voice.Components;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFFiberServiceVoiceRequestActivation : WorkflowBase<DTO.FiberServiceVoiceRequestActivationRequest,
        ReadModel.FiberServiceVoiceRequestActivationResponse,
        WFFiberServiceVoiceRequestActivationValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFFiberServiceVoiceRequestActivation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPFiberServiceVoiceRequestActivation(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
