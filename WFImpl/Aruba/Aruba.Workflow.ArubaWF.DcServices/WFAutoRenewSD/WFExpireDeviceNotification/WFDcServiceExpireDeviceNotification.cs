using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD
{
    public class WFDcServiceExpireDeviceNotification : WorkflowBase<DTO.WFDcServiceExpireDeviceNotificationParameter, RM.WFDcServiceExpireDeviceNotificationResult, NullWorkflowOperationValidator<DTO.WFDcServiceExpireDeviceNotificationParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFDcServiceExpireDeviceNotification(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPDcServiceExpireDeviceNotification(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
