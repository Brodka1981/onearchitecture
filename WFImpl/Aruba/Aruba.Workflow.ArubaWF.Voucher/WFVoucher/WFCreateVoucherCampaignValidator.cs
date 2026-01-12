using Aruba.Business.DTO.Voucher;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFCreateVoucherCampaignValidator : WorkflowOperationValidatorBase<VoucherCampaignCreate>
    {
        public override void Validate(VoucherCampaignCreate body)
        {
            //TODO Validate CompanyCode
        }
    }
}
