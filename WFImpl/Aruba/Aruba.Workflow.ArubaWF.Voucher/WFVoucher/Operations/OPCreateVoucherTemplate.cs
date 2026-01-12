using Aruba.Business.DTO.Voucher;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher.Operations
{
    public class OPCreateVoucherTemplate : OperationBase<VoucherTemplate, int, NullWorkflowOperationValidator<VoucherTemplate>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateVoucherTemplate(VoucherTemplate parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var voucher_ModelInterface = new VOUCHER_ModelInterface(UserContext);

                var templateCreatedResult = voucher_ModelInterface.CreateTemplateAndVoucher(this.Parameter);

                if (templateCreatedResult  != null)
                {
                    this.Result = templateCreatedResult.ID;
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesVoucher.ERR_CREATE_VOUCHER_TEMPLATE)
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

