using Aruba.Business.DTO.Voucher;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFGenerateVoucherBulkValidator : WorkflowOperationValidatorBase<VoucherBulkGeneration>
    {
        public override void Validate(VoucherBulkGeneration body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar(""));

            var baseValidator = new GenerateVoucherValidatorBase();
            baseValidator.Validate(body);
        }    
    }
}