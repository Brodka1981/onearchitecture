using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.WFOrder
{
    public class WFCancelUnpaidOrders : WorkflowBase<CancelUnpaidOrder, CancelUnpaidOrderResult, CancelUnpaidOrderValidator>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFCancelUnpaidOrders(MessageBrokerRequest message) : base(message) { }
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>()
            {
                new OPCancelUnpaidOrder(Parameter)
            };
        }
    }
}
