using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Voucher.WFVoucher.Operations;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFGenerateVoucher : WorkflowBase<VoucherGeneration, VoucherGenerationResult, WFGenerateVoucherValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFGenerateVoucher(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            // Generate voucher
            // what happens if voucher is modified/deleted in the middle?
            steps.Add(new OPGenerateVoucher(this.Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }

        public override void ExecuteNextWorkflowAsync()
        {
        }

        public override VoucherGenerationResult GetResult()
        {
            var opGenerateVoucher = GetStepOperation<OPGenerateVoucher>();
            return opGenerateVoucher.Result;
        }
    }
}
