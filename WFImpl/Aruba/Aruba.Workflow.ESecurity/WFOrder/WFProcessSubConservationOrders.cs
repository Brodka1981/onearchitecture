using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class WFProcessSubConservationOrders : WorkflowBase<ProcessESecurityOrdersRequest,
                                                               ESecurityOrderProcessingResponse,
                                                               NullWorkflowOperationValidator<ProcessESecurityOrdersRequest>
                                                              >
    {
        public WFProcessSubConservationOrders(MessageBrokerRequest message) : base(message)
        { }

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>()
                       {
                           new OPProcessSubConservationOrders(new SubConservationBL(UserContext), Parameter),
                       };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
