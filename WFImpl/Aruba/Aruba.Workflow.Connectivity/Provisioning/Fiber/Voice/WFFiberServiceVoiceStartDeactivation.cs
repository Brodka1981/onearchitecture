using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFFiberServiceVoiceStartDeactivation : WorkflowBase<DTO.FiberServiceVoiceStartDeactivationRequest, ReadModel.FiberServiceVoiceStartDeactivationResult, WFFiberServiceVoiceStartDeactivationValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFFiberServiceVoiceStartDeactivation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPFiberServiceVoiceStartDeactivation(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
