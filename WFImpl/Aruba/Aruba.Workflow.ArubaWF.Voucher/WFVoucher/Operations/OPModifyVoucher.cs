using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class OPModifyVoucher : OperationBase<Business.DTO.Voucher.Voucher, bool, NullWorkflowOperationValidator<Business.DTO.Voucher.Voucher>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPModifyVoucher(Business.DTO.Voucher.Voucher parameter)
            : base(parameter)
        {
            
        }

        public override void Run()
        {
            var VOUCHER_ModelInterface = new VOUCHER_ModelInterface(this.UserContext);

            try
            {
                VOUCHER_ModelInterface.UpdateVoucher(this.Parameter);

                this.Result = true;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesVoucher.ERR_MODIFY_VOUCHER)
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
