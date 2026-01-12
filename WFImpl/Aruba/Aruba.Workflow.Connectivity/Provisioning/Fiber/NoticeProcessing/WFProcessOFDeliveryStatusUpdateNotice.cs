using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessOFDeliveryStatusUpdateNotice : WorkflowBase<DTO.OFDeliveryStatusUpdateNotice, ReadModel.OFNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFDeliveryStatusUpdateNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessOFDeliveryStatusUpdateNotice(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPProcessOFDeliveryStatusUpdateNotice(new DTO.OFGenericStatusUpdateNotice { FullNotice = Parameter }));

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

        private void MapNotice(DTO.OFDeliveryStatusUpdateNotice from, DTO.OFGenericStatusUpdateNotice to)
        {
            to.OrderCodeOLO = from.OrderCodeOLO;
            to.NotificationDate = from.NotificationDate;
            to.NotificationId = from.NotificationId;
            to.NewStatus = MapNewStatus(from.NewStatus);
            to.StatusReasonCode = from.StatusReasonCode;
            to.StatusReasonMessage = from.StatusReasonMessage;
            to.ServiceId = from.ServiceId;
            to.NewActivationAppointmentDay = from.NewActivationAppointmentDay;
            to.NewActivationAppointmentTime = from.NewActivationAppointmentTime;
            to.PinCode = from.PinCode;
            to.Note = from.Note;
            to.UnsuspensionFlag = string.Equals(from.UnsuspensionFlag, DTO.OFDeliveryStatusUpdateNoticeUnsuspensionFlag.True, StringComparison.InvariantCultureIgnoreCase);
        }

        private DTO.OFGenericStatusUpdateNoticeStatus MapNewStatus(string status)
        {
            switch (status)
            {
                case DTO.OFDeliveryStatusUpdateNoticeStatus.Acquired:
                    return DTO.OFGenericStatusUpdateNoticeStatus.Acquired;

                case DTO.OFDeliveryStatusUpdateNoticeStatus.AcquisitionKO:
                    return DTO.OFGenericStatusUpdateNoticeStatus.AcquisitionKO;

                case DTO.OFDeliveryStatusUpdateNoticeStatus.Accepted:
                    return DTO.OFGenericStatusUpdateNoticeStatus.Accepted;

                case DTO.OFDeliveryStatusUpdateNoticeStatus.AcceptationKO:
                    return DTO.OFGenericStatusUpdateNoticeStatus.AcceptationKO;

                case DTO.OFDeliveryStatusUpdateNoticeStatus.Suspended:
                    return DTO.OFGenericStatusUpdateNoticeStatus.Suspended;

                case DTO.OFDeliveryStatusUpdateNoticeStatus.Cancelled:
                    return DTO.OFGenericStatusUpdateNoticeStatus.Cancelled;

                case DTO.OFDeliveryStatusUpdateNoticeStatus.Deactivated:
                    return DTO.OFGenericStatusUpdateNoticeStatus.Deactivated;

                case DTO.OFDeliveryStatusUpdateNoticeStatus.DeactivationKO:
                    return DTO.OFGenericStatusUpdateNoticeStatus.DeactivationKO;

                case DTO.OFDeliveryStatusUpdateNoticeStatus.Modified:
                    return DTO.OFGenericStatusUpdateNoticeStatus.Modified;

                case DTO.OFDeliveryStatusUpdateNoticeStatus.ModificationKO:
                    return DTO.OFGenericStatusUpdateNoticeStatus.ModificationKO;

                default:
                    return DTO.OFGenericStatusUpdateNoticeStatus.Unknown;
            }
        }
    }
}