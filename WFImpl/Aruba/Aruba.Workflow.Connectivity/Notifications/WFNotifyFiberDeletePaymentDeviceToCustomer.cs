using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFNotifyFiberDeletePaymentDeviceToCustomer : WorkflowBase<DTO.FiberDeletePaymentDeviceCustomerNotification, ReadModel.FiberDeletePaymentDeviceCustomerNotificationResult, NullWorkflowOperationValidator<DTO.FiberDeletePaymentDeviceCustomerNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFNotifyFiberDeletePaymentDeviceToCustomer(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberDeletePaymentDeviceCustomerNotification operationParameter = Parameter;

            steps.Add(new OPNotifyFiberDeletePaymentDeviceToCustomer(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}