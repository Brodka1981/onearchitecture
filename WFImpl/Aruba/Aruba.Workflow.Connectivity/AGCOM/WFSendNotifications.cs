using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.AGCOM.Operations;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.AGCOM
{
    public class WFSendNotifications : WorkflowBase<DTO.FiberServiceComplianceSendNotificationsRequest, ReadModel.FiberServiceComplianceSendNotificationsResponse, NullWorkflowOperationValidator<DTO.FiberServiceComplianceSendNotificationsRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFSendNotifications(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPCreateSendNotifications(Parameter)                
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
