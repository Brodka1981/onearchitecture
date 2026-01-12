using Aruba.MessageBrokerSystem.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFWManualActivationStartNotice : WorkflowBase<DTO.FWManualActivationStartNotice, ReadModel.FWManualDeliveryNoticeProcessingResult, NullWorkflowOperationValidator<DTO.FWManualActivationStartNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFWManualActivationStartNotice(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FWManualActivationStartNotice operationParameter = Parameter;

            steps.Add(new OPPrepareFWManualActivationStartNoticeProcessing(operationParameter));
            steps.Add(new OPProcessOFDeliveryStatusUpdateNotice(new DTO.OFGenericStatusUpdateNotice()));

            return steps;
        }

        public override ReadModel.FWManualDeliveryNoticeProcessingResult GetResult() => new ReadModel.FWManualDeliveryNoticeProcessingResult();

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPProcessOFDeliveryStatusUpdateNotice)
            {
                var currentStep = operation as OPProcessOFDeliveryStatusUpdateNotice;
                var preparedNoticeProcessingData = GetStepOperation<OPPrepareFWManualActivationStartNoticeProcessing>().Result;

                currentStep.Parameter.IsMigrationNotice = false;
                currentStep.Parameter.NewActivationAppointmentDay = null;
                currentStep.Parameter.NewActivationAppointmentTime = null;
                currentStep.Parameter.NewStatus = DTO.OFGenericStatusUpdateNoticeStatus.Acquired;
                currentStep.Parameter.Note = null;
                currentStep.Parameter.NotificationDate = DateTime.Now;
                currentStep.Parameter.NotificationId = $"FW_Manual_{preparedNoticeProcessingData.OrderId}_{Guid.NewGuid()}";
                currentStep.Parameter.OrderCodeOLO = Parameter.OrderCode;
                currentStep.Parameter.PinCode = null;
                currentStep.Parameter.ServiceId = null;
                currentStep.Parameter.StatusReasonCode = null;
                currentStep.Parameter.StatusReasonMessage = null;
                currentStep.Parameter.UnsuspensionFlag = false;
                currentStep.Parameter.FullNotice = JsonConvert.SerializeObject(currentStep.Parameter);
            }
        }
    }
}