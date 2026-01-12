using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.IO;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher.Operations
{
    public class OPGenerateVoucher : OperationBase<VoucherGeneration, VoucherGenerationResult, NullWorkflowOperationValidator<VoucherGeneration>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPGenerateVoucher(VoucherGeneration parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var voucher_ModelInterface = new VOUCHER_ModelInterface(UserContext);

                var voucher = Utility.InsertVoucher(this.Parameter, voucher_ModelInterface);

                this.Result = new VoucherGenerationResult()
                {
                    ID = voucher.ID,
                    Code = voucher.Code,
                };
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesVoucher.ERR_GENERATE_VOUCHER)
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
