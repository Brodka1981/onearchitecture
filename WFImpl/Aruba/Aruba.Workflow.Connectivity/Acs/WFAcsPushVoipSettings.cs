using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO.CONNECTIVITY.Acs;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.Acs;

namespace Aruba.Workflow.Connectivity
{
    public class WFAcsPushVoipSettings : WorkflowBase<DTO.FiberServicePushVoipSettingsRequest, ReadModel.FiberServicePushVoipSettingsResponse, NullWorkflowOperationValidator<DTO.FiberServicePushVoipSettingsRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFAcsPushVoipSettings(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPAcsPushVoipSettings(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
