using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessOFIncomingMigrationStatusUpdateNotice : WorkflowBase<DTO.OFIncomingMigrationStatusUpdateNotice, ReadModel.OFNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFIncomingMigrationStatusUpdateNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessOFIncomingMigrationStatusUpdateNotice(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPProcessOFDeliveryStatusUpdateNotice(new DTO.OFGenericStatusUpdateNotice { FullNotice = Parameter, IsMigrationNotice = true }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            var processingStep = operation as OPProcessOFDeliveryStatusUpdateNotice;

            if (processingStep != null)
            {
                MapNotice(Parameter, processingStep.Parameter);
            }
        }

        private void MapNotice(DTO.OFIncomingMigrationStatusUpdateNotice from, DTO.OFGenericStatusUpdateNotice to)
        {
            to.OrderCodeOLO = from.OrderCodeRecipient;
            to.OrderCodeWHS = from.OrderCodeWholesale;
            to.NotificationDate = from.NotificationDate;
            to.NotificationId = from.NotificationId;
            to.NewStatus = MapNewStatus(from.NewStatus);
            to.StatusReasonCode = from.StatusReasonCode;
            to.StatusReasonMessage = from.StatusReasonMessage;
            to.ServiceId = from.FtthService?.ServiceId;
            to.NewActivationAppointmentDay = from.NewActivationAppointmentDay;
            to.NewActivationAppointmentTime = from.NewActivationAppointmentTime;
            to.PinCode = from.FtthService?.PinCode;
            to.Note = from.Note;
            to.UnsuspensionFlag = string.Equals(from.UnsuspensionFlag, DTO.OFIncomingMigrationStatusUpdateNoticeUnsuspensionFlag.True, StringComparison.InvariantCultureIgnoreCase);
        }

        private DTO.OFGenericStatusUpdateNoticeStatus MapNewStatus(string status)
        {
            switch (status)
            {
                case DTO.OFIncomingMigrationStatusUpdateNoticeStatus.Acquired:
                    return DTO.OFGenericStatusUpdateNoticeStatus.Acquired;

                case DTO.OFIncomingMigrationStatusUpdateNoticeStatus.AcquisitionKO:
                    return DTO.OFGenericStatusUpdateNoticeStatus.AcquisitionKO;

                case DTO.OFIncomingMigrationStatusUpdateNoticeStatus.Accepted:
                    return DTO.OFGenericStatusUpdateNoticeStatus.Accepted;

                case DTO.OFIncomingMigrationStatusUpdateNoticeStatus.AcceptationKO:
                    return DTO.OFGenericStatusUpdateNoticeStatus.AcceptationKO;

                case DTO.OFIncomingMigrationStatusUpdateNoticeStatus.Suspended:
                    return DTO.OFGenericStatusUpdateNoticeStatus.Suspended;

                case DTO.OFIncomingMigrationStatusUpdateNoticeStatus.Cancelled:
                    return DTO.OFGenericStatusUpdateNoticeStatus.Cancelled;

                default:
                    return DTO.OFGenericStatusUpdateNoticeStatus.Unknown;
            }
        }
    }
}