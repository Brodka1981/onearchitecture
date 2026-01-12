using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFOrderFiberXboxGamePassVoucher : WorkflowBase<DTO.OrderFiberXboxGamePassVoucherRequest, ReadModel.OrderFiberXboxGamePassVoucherResult, WFOrderFiberXboxGamePassVoucherValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFOrderFiberXboxGamePassVoucher(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.OrderFiberXboxGamePassVoucherRequest operationParameter = Parameter;

            steps.Add(new OPOrderFiberXboxGamePassVoucher(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}