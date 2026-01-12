using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class WFSmsClearCreditOfExpiredProfiles : WorkflowBase<bool, ReadModel.ProfileSchedulerResult, NullWorkflowOperationValidator<bool>>
    {
        public WFSmsClearCreditOfExpiredProfiles(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPSmsClearCreditOfExpiredProfiles(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}