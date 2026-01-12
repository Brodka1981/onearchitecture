using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class WFSendMailForPutSmsAutomaticRenewal : WorkflowBase<DTO.SendMailForPutSmsAutomaticRenewalRequest, ReadModel.SendMailForPutSmsAutomaticRenewalResponse, NullWorkflowOperationValidator<DTO.SendMailForPutSmsAutomaticRenewalRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFSendMailForPutSmsAutomaticRenewal(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSendMailForPutSmsAutomaticRenewal(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}