using Aruba.Business.DTO.Voucher;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFDeleteVoucherValidator : WorkflowOperationValidatorBase<VoucherDeletion>
    {
        public override void Validate(VoucherDeletion body)
        {
            if (body == null) throw new WorkflowOperationException(MessageCodesVoucher.VLD_DELETE_VOUCHER_DATA_REQUIRED.AddPar(""));
            if (body.VoucherID <= 0) throw new WorkflowOperationException(MessageCodesVoucher.VLD_DELETE_VOUCHER_DATA_REQUIRED.AddPar("ID"));
        }
    }
}
