using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{ 
    public class WFFiberServiceVoiceNPForceActivation : WorkflowBase<DTO.FiberServiceVoiceNPForceActivationRequest, ReadModel.FiberServiceVoiceNPForceActivationResponse, NullWorkflowOperationValidator<DTO.FiberServiceVoiceNPForceActivationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFFiberServiceVoiceNPForceActivation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPFiberServiceVoiceNPForceActivation(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
