using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessOFIncomingMigrationRescheduleNotice : WorkflowBase<DTO.OFIncomingMigrationRescheduleNotice, ReadModel.OFNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFIncomingMigrationRescheduleNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessOFIncomingMigrationRescheduleNotice(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPProcessOFDeliveryRescheduleNotice(new DTO.OFGenericRescheduleNotice { FullNotice = Parameter, IsMigrationNotice = true }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            var processingStep = operation as OPProcessOFDeliveryRescheduleNotice;

            if (processingStep != null)
            {
                MapNotice(Parameter, processingStep.Parameter);
            }
        }

        private void MapNotice(DTO.OFIncomingMigrationRescheduleNotice from, DTO.OFGenericRescheduleNotice to)
        {
            to.OrderCodeOLO = from.OrderCodeRecipient;
            to.NotificationDate = from.NotificationDate;
            to.NotificationId = from.NotificationId;
            to.NewActivationAppointmentDay = from.NewActivationAppointmentDay;
            to.NewActivationAppointmentTime = from.NewActivationAppointmentTime;
            to.RescheduleReasonCode = from.RescheduleReasonCode;
            to.RescheduleReasonMessage = from.RescheduleReasonMessage;
        }
    }
}