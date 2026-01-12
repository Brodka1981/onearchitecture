using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.AGCOM.Operations;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.AGCOM
{
    public class WFSendNotificationsProcessingError : WorkflowBase<DTO.FiberServiceComplianceSendNotificationsErrorRequest, ReadModel.FiberServiceComplianceSendNotificationsErrorResponse, NullWorkflowOperationValidator<DTO.FiberServiceComplianceSendNotificationsErrorRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFSendNotificationsProcessingError(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPSendNotificationsProcessingError(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
