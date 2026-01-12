using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFCreateVoucherDiscountUsed : WorkflowBase<VoucherDiscountUsed, VoucherDiscountUsedResult, WFCreateVoucherDiscountUsedValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFCreateVoucherDiscountUsed(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCreateVoucherDiscountUsed(this.Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override VoucherDiscountUsedResult GetResult()
        {
            var opUseVoucher = this.GetStepOperation<OPCreateVoucherDiscountUsed>();
            return opUseVoucher.Result;
        }
    }
}
