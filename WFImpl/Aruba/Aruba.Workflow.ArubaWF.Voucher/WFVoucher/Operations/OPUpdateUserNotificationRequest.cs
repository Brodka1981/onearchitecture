using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher.Operations
{
    public class OPUpdateUserNotificationRequest : OperationBase<VoucherUserNotification, VoucherUserNotificationResult, NullWorkflowOperationValidator<VoucherUserNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateUserNotificationRequest(VoucherUserNotification parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var voucher_ModelInterface = new VOUCHER_ModelInterface(UserContext);

                voucher_ModelInterface.UpdateVoucherNotification(
                    this.Parameter.ID,
                    string.Empty,
                    VoucherNotificationStatus.Success,
                    DateTime.UtcNow
                );

                this.Result = new VoucherUserNotificationResult
                {

                };
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesVoucher.ERR_UPDATE_USER_NOTIFICATION)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
