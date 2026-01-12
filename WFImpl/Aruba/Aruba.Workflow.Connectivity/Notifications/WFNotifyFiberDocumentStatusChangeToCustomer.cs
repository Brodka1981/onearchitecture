using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
        public class WFNotifyFiberDocumentStatusChangeToCustomer : WorkflowBase<DTO.FiberDocumentStatusChangeCustomerNotification, ReadModel.FiberDocumentStatusChangeCustomerNotificationResult, NullWorkflowOperationValidator<DTO.FiberDocumentStatusChangeCustomerNotification>>
        {
            public override bool CanReverse { get { return false; } }
            public override bool CanRetry { get { return true; } }

            public WFNotifyFiberDocumentStatusChangeToCustomer(MessageBrokerRequest message) : base(message) { }

            public override ObservableCollection<IOperationBase> GetSteps()
            {
                var steps = new ObservableCollection<IOperationBase>();
                DTO.FiberDocumentStatusChangeCustomerNotification operationParameter = Parameter;

                steps.Add(new OPNotifyFiberDocumentStatusChangeToCustomer(operationParameter));

                return steps;
            }

            public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
            {
            }
        }
}

