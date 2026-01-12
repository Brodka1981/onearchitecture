using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Sms
{
    public class WFSmsClearProfileCredit : WorkflowBase<SmsClearProfileCreditInternal, SmsClearProfileCreditResult, NullWorkflowOperationValidator<SmsClearProfileCreditInternal>>
    {
        public WFSmsClearProfileCredit(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPSmsClearProfileCredit(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}