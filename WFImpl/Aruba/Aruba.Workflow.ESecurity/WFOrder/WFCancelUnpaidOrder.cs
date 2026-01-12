using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class WFCancelUnpaidOrder : WorkflowBase<CustAreaOderRequest, List<CustAreaOrderResponse>,NullWorkflowOperationValidator<CustAreaOderRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }        
        public WFCancelUnpaidOrder(MessageBrokerRequest message): base(message) { }
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation){ } 

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>() {
                new OPCancelUnpaidOrder(Parameter)
            };
        }

    }
}
