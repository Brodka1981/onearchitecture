using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFModifyVoucher : WorkflowBase<Business.DTO.Voucher.Voucher, bool, NullWorkflowOperationValidator<Business.DTO.Voucher.Voucher>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFModifyVoucher(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPModifyVoucher(this.Parameter));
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
