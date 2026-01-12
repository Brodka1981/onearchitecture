using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class WFSmsCheckMobytProfilesStatus : WorkflowBase<DTO.SmsCheckMobytProfilesStatus, ReadModel.ProfileSchedulerResult, NullWorkflowOperationValidator<DTO.SmsCheckMobytProfilesStatus>>
    {
        public WFSmsCheckMobytProfilesStatus(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OPSmsCheckMobytProfilesStatus(Parameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}