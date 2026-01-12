using Aruba.Business.DTO.Voucher;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFDeleteVoucherDiscountUsedValidator : WorkflowOperationValidatorBase<VoucherDiscountUsedDeletion>
    {
        public override void Validate(VoucherDiscountUsedDeletion body)
        {
            if (body == null) throw new WorkflowOperationException(MessageCodesVoucher.VLD_DELETE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED);

            if (body.UseID == Guid.Empty) throw new WorkflowOperationException(MessageCodesVoucher.VLD_DELETE_VOUCHER_DISCOUNT_USED_DATA_REQUIRED.AddPar("UseID"));
        }
    }
}
