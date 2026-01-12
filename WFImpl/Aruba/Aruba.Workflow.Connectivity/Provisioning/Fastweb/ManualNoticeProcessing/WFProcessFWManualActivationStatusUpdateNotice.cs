using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFWManualActivationStatusUpdateNotice : WorkflowBase<DTO.FWManualActivationStatusUpdateNotice, ReadModel.FWManualDeliveryNoticeProcessingResult, NullWorkflowOperationValidator<DTO.FWManualActivationStatusUpdateNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFWManualActivationStatusUpdateNotice(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FWManualActivationStatusUpdateNotice operationParameter = Parameter;

            steps.Add(new OPPrepareFWManualActivationStatusUpdateNoticeProcessing(operationParameter));

            switch (Parameter.EventType)
            {
                case DTO.Enums.FiberServiceEventType.DacConfirmed:
                    steps.Add(new OPProcessOFDeliveryRescheduleNotice(new DTO.OFGenericRescheduleNotice()));
                    break;

                case DTO.Enums.FiberServiceEventType.LineActivationFailed:
                    steps.Add(new OPProcessOFDeliveryCompletionOrderNotice(new DTO.OFGenericCompletionOrderNotice()));
                    break;

                default:
                    steps.Add(new OPProcessOFDeliveryStatusUpdateNotice(new DTO.OFGenericStatusUpdateNotice()));
                    break;
            }

            return steps;
        }

        public override ReadModel.FWManualDeliveryNoticeProcessingResult GetResult() => new ReadModel.FWManualDeliveryNoticeProcessingResult();

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            var currentDate = DateTime.Now;

            if (operation is OPProcessOFDeliveryRescheduleNotice)
            {
                var currentStep = operation as OPProcessOFDeliveryRescheduleNotice;
                var preparedNoticeProcessingData = GetStepOperation<OPPrepareFWManualActivationStatusUpdateNoticeProcessing>().Result;

                currentStep.Parameter.IsMigrationNotice = false;
                currentStep.Parameter.NewActivationAppointmentDay = preparedNoticeProcessingData.ActivationAppointmentDay.Value;
                currentStep.Parameter.NewActivationAppointmentTime = preparedNoticeProcessingData.ActivationAppointmentTime;
                currentStep.Parameter.NotificationDate = currentDate;
                currentStep.Parameter.NotificationId = $"FW_Manual_{preparedNoticeProcessingData.OrderId}_{Guid.NewGuid()}";
                currentStep.Parameter.OrderCodeOLO = preparedNoticeProcessingData.WorkOrderCode;
                currentStep.Parameter.RescheduleReasonCode = null;
                currentStep.Parameter.RescheduleReasonMessage = null;
                currentStep.Parameter.FullNotice = JsonConvert.SerializeObject(currentStep.Parameter);
            }
            else if (operation is OPProcessOFDeliveryCompletionOrderNotice)
            {
                var currentStep = operation as OPProcessOFDeliveryCompletionOrderNotice;
                var preparedNoticeProcessingData = GetStepOperation<OPPrepareFWManualActivationStatusUpdateNoticeProcessing>().Result;

                currentStep.Parameter.AdditionalServiceDeliveries = null;
                currentStep.Parameter.CompletionDay = currentDate;
                currentStep.Parameter.CompletionResult = false;
                currentStep.Parameter.CompletionTime = null;
                currentStep.Parameter.CosCode = null;
                currentStep.Parameter.DeviceDeliveries = null;
                currentStep.Parameter.IsMigrationNotice = false;
                currentStep.Parameter.Note = null;
                currentStep.Parameter.NotificationDate = currentDate;
                currentStep.Parameter.NotificationId = $"FW_Manual_{preparedNoticeProcessingData.OrderId}_{Guid.NewGuid()}";
                currentStep.Parameter.OrderCodeOLO = preparedNoticeProcessingData.WorkOrderCode;
                currentStep.Parameter.ResourceId = null;
                currentStep.Parameter.ResultReasonCode = null;
                currentStep.Parameter.ResultReasonMessage = null;
                currentStep.Parameter.FullNotice = JsonConvert.SerializeObject(currentStep.Parameter);
            }
            else if (operation is OPProcessOFDeliveryStatusUpdateNotice)
            {
                var currentStep = operation as OPProcessOFDeliveryStatusUpdateNotice;
                var preparedNoticeProcessingData = GetStepOperation<OPPrepareFWManualActivationStatusUpdateNoticeProcessing>().Result;

                currentStep.Parameter.IsMigrationNotice = false;
                currentStep.Parameter.NewActivationAppointmentDay = null;
                currentStep.Parameter.NewActivationAppointmentTime = null;
                currentStep.Parameter.NewStatus = (DTO.OFGenericStatusUpdateNoticeStatus)preparedNoticeProcessingData.Status;
                currentStep.Parameter.Note = null;
                currentStep.Parameter.NotificationDate = currentDate;
                currentStep.Parameter.NotificationId = $"FW_Manual_{preparedNoticeProcessingData.OrderId}_{Guid.NewGuid()}";
                currentStep.Parameter.OrderCodeOLO = preparedNoticeProcessingData.WorkOrderCode;
                currentStep.Parameter.PinCode = null;
                currentStep.Parameter.ServiceId = preparedNoticeProcessingData.ServiceId;
                currentStep.Parameter.StatusReasonCode = preparedNoticeProcessingData.StatusReasonCode;
                currentStep.Parameter.StatusReasonMessage = preparedNoticeProcessingData.StatusReasonMessage;
                currentStep.Parameter.UnsuspensionFlag = preparedNoticeProcessingData.IsResume;
                currentStep.Parameter.FullNotice = JsonConvert.SerializeObject(currentStep.Parameter);
            }
        }
    }
}