using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Voucher.WFVoucher.Operations;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFUpdateVoucherTemplate : WorkflowBase<VoucherTemplate, UpdateTemplateAndVoucherResult, WFUpdateVoucherTemplateValidator>
    {
        //TODO: VoucherTemplates - check workflow create
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFUpdateVoucherTemplate(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPUpdateVoucherTemplate(this.Parameter));

            return steps;
        }


        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }

}
