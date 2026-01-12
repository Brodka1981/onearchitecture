using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFNotifyNewOfferAvailabilityToCustomer : WorkflowBase<DTO.NewOfferAvailabilityCustomerNotification, ReadModel.FiberNotificationEmptyResult, WFNotifyNewOfferAvailabilityToCustomerValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFNotifyNewOfferAvailabilityToCustomer(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.NewOfferAvailabilityCustomerNotification operationParameter = Parameter;

            steps.Add(new OPNotifyNewOfferAvailabilityToCustomer(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}