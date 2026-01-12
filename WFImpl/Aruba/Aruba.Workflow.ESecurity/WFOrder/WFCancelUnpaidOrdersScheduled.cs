using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class WFCancelUnpaidOrdersScheduled : WorkflowBase<CustAreaUnpaidOdersTypeRequest, List<CustAreaOrderResponse>, NullWorkflowOperationValidator<CustAreaUnpaidOdersTypeRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFCancelUnpaidOrdersScheduled(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>()
            {
                new OPRetrieveUnpaidOrders(Parameter),
                new OPCancelUnpaidOrder(new CustAreaOderRequest()),
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 2:
                    GetStepOperation<OPCancelUnpaidOrder>().Parameter.IDOrders = new List<int>(GetStepOperation<OPRetrieveUnpaidOrders>().Result.UnpaidOrders);
                break;
                    
            }
        }
    }
}
