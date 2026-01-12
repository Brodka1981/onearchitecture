using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class WFCancelExpiredDcServicesOrders : WorkflowBase<DTO.CancelExpiredDcServicesOrdersParameter, RM.CancelExpiredDcServicesOrdersResponse, NullWorkflowOperationValidator<DTO.CancelExpiredDcServicesOrdersParameter>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFCancelExpiredDcServicesOrders(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OPCancelExpiredDcServicesOrders(Parameter),
                new OPCancelExpiredDcServicesMultiOrders(Parameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
