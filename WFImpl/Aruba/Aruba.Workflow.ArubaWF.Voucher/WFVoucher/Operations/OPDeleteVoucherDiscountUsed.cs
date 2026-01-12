using Aruba.Business.DTO.Voucher;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class OPDeleteVoucherDiscountUsed : OperationBase<VoucherDiscountUsedDeletion, bool, NullWorkflowOperationValidator<VoucherDiscountUsedDeletion>>
    {    
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPDeleteVoucherDiscountUsed(VoucherDiscountUsedDeletion parameter)
            : base(parameter)
        {
          
        }

        public override void Run()
        {
            var VOUCHER_ModelInterface = new VOUCHER_ModelInterface(this.UserContext);

            try
            {
                VOUCHER_ModelInterface.DeleteVoucherDiscountUsed(this.Parameter);

                this.Result = true;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesVoucher.ERR_DELETE_VOUCHER_DISCOUNT_USED)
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
