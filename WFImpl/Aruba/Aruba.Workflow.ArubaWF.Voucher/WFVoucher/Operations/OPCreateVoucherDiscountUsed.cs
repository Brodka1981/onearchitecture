using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class OPCreateVoucherDiscountUsed : OperationBase<VoucherDiscountUsed, VoucherDiscountUsedResult, NullWorkflowOperationValidator<VoucherDiscountUsed>>
    {       
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPCreateVoucherDiscountUsed(VoucherDiscountUsed parameter)
            : base(parameter)
        {
          
        }

        public override void Run()
        {
            try
            {               
                var VOUCHER_ModelInterface = new VOUCHER_ModelInterface(this.UserContext);
                this.Result = VOUCHER_ModelInterface.CreateVoucherDiscountUsed(this.Parameter);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesVoucher.ERR_CREATE_VOUCHER_DISCOUNT_USED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
