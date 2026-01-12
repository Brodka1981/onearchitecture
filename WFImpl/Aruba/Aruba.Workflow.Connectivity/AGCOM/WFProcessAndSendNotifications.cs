using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.AGCOM.Operations;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.AGCOM
{
    public class WFProcessAndSendNotifications : WorkflowBase<DTO.FiberServiceComplianceCommunicationProcessAndSendParameters, ReadModel.FiberServiceComplianceCommunicationProcessAndSendResult, NullWorkflowOperationValidator<DTO.FiberServiceComplianceCommunicationProcessAndSendParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessAndSendNotifications(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPProcessNotifications(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
