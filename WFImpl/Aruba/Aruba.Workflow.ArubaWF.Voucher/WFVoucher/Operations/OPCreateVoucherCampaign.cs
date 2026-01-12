using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher.Operations
{
    public class OPCreateVoucherCampaign : OperationBase<VoucherCampaignCreate, CreateVoucherCampaignResult, NullWorkflowOperationValidator<VoucherCampaignCreate>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateVoucherCampaign(VoucherCampaignCreate parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var voucher_ModelInterface = new VOUCHER_ModelInterface(UserContext);

                this.Result = voucher_ModelInterface.CreateVoucherCampaign(this.Parameter.CompanyCode, this.Parameter.Description, this.Parameter.ExternalCode);

            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesVoucher.ERR_CREATE_VOUCHER_CAMPAIGN)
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
