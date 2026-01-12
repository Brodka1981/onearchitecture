using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFFiberServiceVoiceCreateMNUser : WorkflowBase<DTO.FiberServiceVoiceCreateMNUserRequest, ReadModel.FiberServiceVoiceCreateMNUserResponse, NullWorkflowOperationValidator<DTO.FiberServiceVoiceCreateMNUserRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFFiberServiceVoiceCreateMNUser(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPFiberServiceVoiceCreateMNUser(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
