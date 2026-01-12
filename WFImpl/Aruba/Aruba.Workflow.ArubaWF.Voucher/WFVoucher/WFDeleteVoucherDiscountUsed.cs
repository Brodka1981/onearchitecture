using Aruba.Business.DTO.Voucher;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFDeleteVoucherDiscountUsed : WorkflowBase<VoucherDiscountUsedDeletion, bool, NullWorkflowOperationValidator<VoucherDiscountUsedDeletion>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFDeleteVoucherDiscountUsed(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPDeleteVoucherDiscountUsed(this.Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override bool GetResult()
        {
            var opDeleteVoucherUse = this.GetStepOperation<OPDeleteVoucherDiscountUsed>();
            return opDeleteVoucherUse.Result;
        }
    }
}
