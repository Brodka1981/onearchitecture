using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessOFDeliveryCompletionOrderNotice : WorkflowBase<DTO.OFDeliveryCompletionOrderNotice, ReadModel.OFNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFDeliveryCompletionOrderNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessOFDeliveryCompletionOrderNotice(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPProcessOFDeliveryCompletionOrderNotice(new DTO.OFGenericCompletionOrderNotice { FullNotice = Parameter }));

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

        private void MapNotice(DTO.OFDeliveryCompletionOrderNotice from, DTO.OFGenericCompletionOrderNotice to)
        {
            to.OrderCodeOLO = from.OrderCodeOLO;
            to.NotificationDate = from.NotificationDate;
            to.NotificationId = from.NotificationId;
            to.CompletionResult = MapCompletionResult(from.CompletionResult);
            to.ResultReasonCode = from.ResultReasonCode;
            to.ResultReasonMessage = from.ResultReasonMessage;
            to.ResourceId = from.ResourceId;
            to.CompletionDay = from.CompletionDate;
            to.Note = from.Note;
            to.CosCode = from.CosCode;

            if (from.AdditionalServiceDeliveries != null)
            {
                to.AdditionalServiceDeliveries = from.AdditionalServiceDeliveries.Select(delivery => new DTO.OFGenericCompletionOrderNoticeAdditionalServiceDelivery
                {
                    ServiceName = delivery.ServiceName,
                    DeliveryStatus = GetAdditionalServiceDeliveryStatus(delivery.DeliveryResult),
                    ResultReasonCode = delivery.ResultReasonCode,
                    ResultReasonMessage = delivery.ResultReasonMessage
                }).ToList();
            }

            if (from.DeviceDeliveries != null)
            {
                to.DeviceDeliveries = from.DeviceDeliveries.Select(delivery => new DTO.OFGenericCompletionOrderNoticeDeviceDelivery
                {
                    DeviceType = delivery.DeviceType,
                    DeliveryStatus = GetDeviceDeliveryStatus(delivery.DeliveryResult),
                    DeviceId = delivery.DeviceId,
                    ResultReasonCode = delivery.ResultReasonCode,
                    ResultReasonMessage = delivery.ResultReasonMessage
                }).ToList();
            }
        }

        private bool MapCompletionResult(string result) => result == DTO.OFDeliveryCompletionOrderNoticeCompletionResult.Success;

        private DTO.Enums.FiberServiceAdditionalDeliveryStatus GetAdditionalServiceDeliveryStatus(string deliveryResult)
        {
            switch (deliveryResult)
            {
                case DTO.OFDeliveryCompletionOrderNoticeAdditionalServiceDeliveryResult.Success:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.ServiceEffective;

                case DTO.OFDeliveryCompletionOrderNoticeAdditionalServiceDeliveryResult.Failure:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.ServiceNotEffective;

                default:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.Unknown;
            }
        }

        private DTO.Enums.FiberServiceAdditionalDeliveryStatus GetDeviceDeliveryStatus(string deliveryResult)
        {
            switch (deliveryResult)
            {
                case DTO.OFDeliveryCompletionOrderNoticeDeviceDeliveryResult.NotDelivered:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.DeviceNotDelivered;

                case DTO.OFDeliveryCompletionOrderNoticeDeviceDeliveryResult.OnlyDelivered:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.DeviceDelivered;

                case DTO.OFDeliveryCompletionOrderNoticeDeviceDeliveryResult.DeliveredAndInstalled:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.DeviceDeliveredInstalled;

                case DTO.OFDeliveryCompletionOrderNoticeDeviceDeliveryResult.DeliveredNotInstalled:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.DeviceDeliveredNotInstalled;

                case DTO.OFDeliveryCompletionOrderNoticeDeviceDeliveryResult.OnlyInstalled:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.DeviceInstalled;

                case DTO.OFDeliveryCompletionOrderNoticeDeviceDeliveryResult.NotInstalled:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.DeviceNotInstalled;

                default:
                    return DTO.Enums.FiberServiceAdditionalDeliveryStatus.Unknown;
            }
        }
    }
}