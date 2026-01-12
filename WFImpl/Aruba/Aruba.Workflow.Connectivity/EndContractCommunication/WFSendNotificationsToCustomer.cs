using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using Aruba.Workflow.Connectivity.EndContractCommunication.Operations;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.EndContractCommunication
{
    public class WFSendNotificationsToCustomer : WorkflowBase<DTO.EndContractCommunicationSendNotificationParameters, ReadModel.EndContractCommunicationSendNotificationResponse, NullWorkflowOperationValidator<DTO.EndContractCommunicationSendNotificationParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFSendNotificationsToCustomer(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPSendNotificationsToCustomer(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
