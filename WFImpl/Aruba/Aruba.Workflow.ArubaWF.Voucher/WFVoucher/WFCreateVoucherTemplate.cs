using Aruba.Business.DTO.Voucher;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Voucher.WFVoucher.Operations;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFCreateVoucherTemplate : WorkflowBase<VoucherTemplate, int, WFCreateVoucherTemplateValidator>
    {
        //TODO: VoucherTemplates - check workflow create
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFCreateVoucherTemplate(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPCreateVoucherTemplate(this.Parameter));

            return steps;
        }


        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }

    }

}
