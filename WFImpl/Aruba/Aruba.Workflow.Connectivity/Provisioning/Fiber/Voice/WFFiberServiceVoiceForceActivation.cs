using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{ 
    public class WFFiberServiceVoiceForceActivation : WorkflowBase<DTO.FiberServiceVoiceForceActivationRequest, ReadModel.FiberServiceVoiceForceActivationResponse, NullWorkflowOperationValidator<DTO.FiberServiceVoiceForceActivationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFFiberServiceVoiceForceActivation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPFiberServiceVoiceForceActivation(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
