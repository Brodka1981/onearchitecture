using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class WFDisableFPSmsAutomaticRenewal : WorkflowBase<DTO.SmsDisableAutoRenew, List<ReadModel.SmsAutomaticDisableResult>, NullWorkflowOperationValidator<DTO.SmsDisableAutoRenew>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFDisableFPSmsAutomaticRenewal(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSmsDisableAutoRenewPF(Parameter));
            return steps;
        }

        public override void ExecuteNextWorkflowAsync()
        {
            //if (Result.co)
            //{
            //SendNotifications();
            //}
        }

        private void SendNotifications()
        {
        }
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }


        public override List<ReadModel.SmsAutomaticDisableResult> GetResult()
        {
            List<ReadModel.SmsAutomaticDisableResult> autoRenewUpdateResult = GetStepOperation<OPSmsDisableAutoRenewPF>().Result;
            return autoRenewUpdateResult;
        }
    }
}