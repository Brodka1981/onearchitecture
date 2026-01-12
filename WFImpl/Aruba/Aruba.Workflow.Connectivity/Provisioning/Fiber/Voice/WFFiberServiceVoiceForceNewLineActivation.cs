using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFFiberServiceVoiceForceNewLineActivation : WorkflowBase<DTO.FiberServiceVoiceForceNewLineActivationRequest, ReadModel.FiberServiceVoiceForceNewLineActivationResponse, NullWorkflowOperationValidator<DTO.FiberServiceVoiceForceNewLineActivationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFFiberServiceVoiceForceNewLineActivation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPFiberServiceVoiceForceNewLineActivation(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
