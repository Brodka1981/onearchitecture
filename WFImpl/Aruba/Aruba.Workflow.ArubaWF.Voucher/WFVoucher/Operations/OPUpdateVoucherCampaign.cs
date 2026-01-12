using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher.Operations
{
    public class OPUpdateVoucherCampaign : OperationBase<VoucherCampaignUpdate, UpdateVoucherCampaignResult, NullWorkflowOperationValidator<VoucherCampaignUpdate>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateVoucherCampaign(VoucherCampaignUpdate parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var voucher_ModelInterface = new VOUCHER_ModelInterface(UserContext);

                this.Result = voucher_ModelInterface.UpdateVoucherCampaign(this.Parameter.ID, this.Parameter.Description, this.Parameter.ExternalCode);

            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesVoucher.ERR_UPDATE_VOUCHER_CAMPAIGN)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {

        }
    }
}
