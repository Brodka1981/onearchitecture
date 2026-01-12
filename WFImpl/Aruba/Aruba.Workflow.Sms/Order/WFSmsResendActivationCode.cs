using System.Collections.ObjectModel;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Sms
{
    public class WFSmsResendActivationCode : WorkflowBase<SmsResendActivationCodeRequest, bool, NullWorkflowOperationValidator<SmsResendActivationCodeRequest>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFSmsResendActivationCode(MessageBrokerRequest message) : base(message) { }
        
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSmsResendActivationCode(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }
    }
}