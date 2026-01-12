using Aruba.Business.DTO.Voucher;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFGenerateTemplateVoucherValidator : WorkflowOperationValidatorBase<VoucherTemplateInfo>
    {
        public override void Validate(VoucherTemplateInfo body)
        {
            if (body == null) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED);
        }
    }
}
