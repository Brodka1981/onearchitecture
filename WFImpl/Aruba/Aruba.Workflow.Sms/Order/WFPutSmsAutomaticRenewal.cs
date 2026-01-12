using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class WFPutSmsAutomaticRenewal : WorkflowBase<DTO.SmsAutomaticRenewalInternal, bool, PutSmsAutomaticRenewalValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }


        public WFPutSmsAutomaticRenewal(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPUpdateSmsAutomaticRenewal(Parameter));

            return steps;
        }

        public override void ExecuteNextWorkflowAsync()
        {
            if (Result && !Parameter.SkipNotification)
            {
                SendNotifications();
            }
        }

        private void SendNotifications()
        {
            ReadModel.SmsAutomaticRenewalResult autoRenewUpdateResult = GetStepOperation<OPUpdateSmsAutomaticRenewal>().Result;

            var request = new DTO.SendMailForPutSmsAutomaticRenewalRequest
            {
                UserLogin = Parameter.UserLogin,
                ServiceId = Parameter.ServiceId,
                AddressIp = Parameter.AddressIp,
                SendActivationNotification = autoRenewUpdateResult.IsActivationMade,
                SendDeactivationNotification = autoRenewUpdateResult.IsDeactivationMade
            };

            ExecuteWorkflowAsync("Aruba.Workflow.Sms", "Aruba.Workflow.Sms.WFSendMailForPutSmsAutomaticRenewal", request);
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override bool GetResult()
        {
            ReadModel.SmsAutomaticRenewalResult autoRenewUpdateResult = GetStepOperation<OPUpdateSmsAutomaticRenewal>().Result;
            return autoRenewUpdateResult != null && autoRenewUpdateResult.IsSuccess;
        }
    }
}