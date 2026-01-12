using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Voucher.WFVoucher.Operations;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFNotifyVoucher : WorkflowBase<VoucherUserNotification, VoucherUserNotificationResult, NullWorkflowOperationValidator<VoucherUserNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFNotifyVoucher(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPCreateUserNotificationRequest(this.Parameter));

            steps.Add(new OPSendNotificationEvent(this.Parameter));

            steps.Add(new OPUpdateUserNotificationRequest(this.Parameter));

            return steps;
        }
  
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

            switch (CurrentStepNumber)
            {
                case 1:
                    break;

                case 2:

                     // todo log some error
                    var opCreateUserNotificationRequest = GetStepOperation<OPCreateUserNotificationRequest>().Result;
                    break;

                case 3:

                    break;

            }
        }

        public override VoucherUserNotificationResult GetResult()
        {
            return new VoucherUserNotificationResult() { };
        }

     }
}
