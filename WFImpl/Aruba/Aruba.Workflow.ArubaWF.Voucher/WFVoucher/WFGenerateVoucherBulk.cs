using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Voucher.WFVoucher.Operations;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFGenerateVoucherBulk : WorkflowBase<VoucherBulkGeneration, VoucherBulkGenerationResult, WFGenerateVoucherBulkValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFGenerateVoucherBulk(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPGenerateVoucherBulk(this.Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }
    }
}