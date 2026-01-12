using Aruba.Business.DTO.Voucher;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFDeleteVoucherTemplateValidator : WorkflowOperationValidatorBase<TemplateDeletion>
    {
        public override void Validate(TemplateDeletion body)
        {
            if (body == null) throw new WorkflowOperationException(MessageCodesVoucher.VLD_DELETE_TEMPLATE_DATA_REQUIRED);
        }
    }
}
