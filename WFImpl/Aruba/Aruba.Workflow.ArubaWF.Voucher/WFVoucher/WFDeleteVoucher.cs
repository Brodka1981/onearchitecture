using Aruba.Business.DTO.Voucher;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFDeleteVoucher : WorkflowBase<VoucherDeletion, bool, WFDeleteVoucherValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFDeleteVoucher(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPDeleteVoucher(this.Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }

        public override bool GetResult()
        {
            return true;
        }
    }
}
