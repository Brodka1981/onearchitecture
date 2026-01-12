using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessVoucherNotifications : WorkflowBase<DTO.ProcessVoucherNotificationsParameter, ReadModel.ProcessVoucherNotificationsResult, NullWorkflowOperationValidator<DTO.ProcessVoucherNotificationsParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessVoucherNotifications(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ProcessVoucherNotificationsParameter operationParameter = Parameter;

            steps.Add(new OPProcessVoucherNotifications(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
