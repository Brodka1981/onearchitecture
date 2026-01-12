using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher.Operations
{
    public class OPUpdateVoucherTemplate : OperationBase<VoucherTemplate, UpdateTemplateAndVoucherResult, NullWorkflowOperationValidator<VoucherTemplate>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateVoucherTemplate(VoucherTemplate parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var voucher_ModelInterface = new VOUCHER_ModelInterface(UserContext);

                this.Result = voucher_ModelInterface.UpdateTemplateAndVoucher(this.Parameter);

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
