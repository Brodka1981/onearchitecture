using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessOFIncomingMigrationCompletionOrderNotice : WorkflowBase<DTO.OFIncomingMigrationCompletionOrderNotice, ReadModel.OFNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFIncomingMigrationCompletionOrderNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessOFIncomingMigrationCompletionOrderNotice(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPProcessOFDeliveryCompletionOrderNotice(new DTO.OFGenericCompletionOrderNotice { FullNotice = Parameter, IsMigrationNotice = true }));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            var processingStep = operation as OPProcessOFDeliveryCompletionOrderNotice;

            if (processingStep != null)
            {
                MapNotice(Parameter, processingStep.Parameter);
            }
        }

        private void MapNotice(DTO.OFIncomingMigrationCompletionOrderNotice from, DTO.OFGenericCompletionOrderNotice to)
        {
            to.OrderCodeOLO = from.OrderCodeRecipient;
            to.NotificationDate = from.NotificationDate;
            to.NotificationId = from.NotificationId;
            to.CompletionResult = MapCompletionResult(from.CompletionResult);
            to.ResultReasonCode = from.ResultReasonCode;
            to.ResultReasonMessage = from.ResultReasonMessage;
            to.ResourceId = from.CorCode;
            to.CompletionDay = from.CompletionDay;
            to.CompletionTime = from.CompletionTime;
            to.Note = from.Note;
            to.CosCode = from.CosCode;

            if (from.OptionalServices?.AdditionalServiceDeliveries != null)
            {
                to.AdditionalServiceDeliveries = from.OptionalServices.AdditionalServiceDeliveries.Select(delivery => new DTO.OFGenericCompletionOrderNoticeAdditionalServiceDelivery
                {
                    ServiceName = delivery.ServiceName,
                    DeliveryStatus = GetAdditionalServiceDeliveryStatus(delivery.DeliveryResult),
                    ResultReasonCode = delivery.ResultReasonCode,
                    ResultReasonMessage = delivery.ResultReasonMessage
                }).ToList();
            }

            if (from.OptionalServices?.DeviceDeliveries != null)
            {
                to.DeviceDeliveries = from.OptionalServices.DeviceDeliveries.Select(delivery => new DTO.OFGenericCompletionOrderNoticeDeviceDelivery
                {
                    DeviceType = delivery.DeviceType,
                    DeliveryStatus = GetDeviceDeliveryStatus(delivery.DeliveryResult),
                    DeviceId = delivery.DeviceId,
                    ResultReasonCode = delivery.ResultReasonCode,
                    ResultReasonMessage = delivery.ResultReasonMessage
                }).ToList();
            }
        }

        private bool MapCompletionResult(string result) => result == DTO.OFIncomingMigrationCompletionOrderNoticeCompletionResult.Success;

        private DTO.Enums.FiberServiceAdditionalDeliveryStatus GetAdditionalServiceDeliveryStatus(string deliveryResult)
        {
            switch (deliveryResult)
            {
                case DTO.OFIncomingMigrationCompletionOrderNoticeAdditionalServiceDeliveryResult.Success:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.ServiceEffective;

                case DTO.OFIncomingMigrationCompletionOrderNoticeAdditionalServiceDeliveryResult.Failure:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.ServiceNotEffective;

                default:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.Unknown;
            }
        }

        private DTO.Enums.FiberServiceAdditionalDeliveryStatus GetDeviceDeliveryStatus(string deliveryResult)
        {
            switch (deliveryResult)
            {
                case DTO.OFIncomingMigrationCompletionOrderNoticeDeviceDeliveryResult.NotDelivered:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.DeviceNotDelivered;

                case DTO.OFIncomingMigrationCompletionOrderNoticeDeviceDeliveryResult.OnlyDelivered:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.DeviceDelivered;

                case DTO.OFIncomingMigrationCompletionOrderNoticeDeviceDeliveryResult.DeliveredAndInstalled:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.DeviceDeliveredInstalled;

                case DTO.OFIncomingMigrationCompletionOrderNoticeDeviceDeliveryResult.DeliveredNotInstalled:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.DeviceDeliveredNotInstalled;

                case DTO.OFIncomingMigrationCompletionOrderNoticeDeviceDeliveryResult.OnlyInstalled:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.DeviceInstalled;

                case DTO.OFIncomingMigrationCompletionOrderNoticeDeviceDeliveryResult.NotInstalled:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.DeviceNotInstalled;

                default:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.Unknown;
            }
        }
    }
}