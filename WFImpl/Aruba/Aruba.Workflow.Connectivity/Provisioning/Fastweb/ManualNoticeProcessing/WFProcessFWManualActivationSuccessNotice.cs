using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFWManualActivationSuccessNotice : WorkflowBase<DTO.FWManualActivationSuccessNotice, ReadModel.FWManualDeliveryNoticeProcessingResult, NullWorkflowOperationValidator<DTO.FWManualActivationSuccessNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFWManualActivationSuccessNotice(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FWManualActivationSuccessNotice operationParameter = Parameter;

            steps.Add(new OPPrepareFWManualActivationSuccessNoticeProcessing(operationParameter));
            steps.Add(new OPProcessOFDeliveryCompletionOrderNotice(new DTO.OFGenericCompletionOrderNotice()));

            return steps;
        }

        public override ReadModel.FWManualDeliveryNoticeProcessingResult GetResult() => new ReadModel.FWManualDeliveryNoticeProcessingResult();

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPProcessOFDeliveryCompletionOrderNotice)
            {
                var currentStep = operation as OPProcessOFDeliveryCompletionOrderNotice;
                var preparedNoticeProcessingData = GetStepOperation<OPPrepareFWManualActivationSuccessNoticeProcessing>().Result;

                currentStep.Parameter.AdditionalServiceDeliveries = new List<DTO.OFGenericCompletionOrderNoticeAdditionalServiceDelivery>
                {
                    new DTO.OFGenericCompletionOrderNoticeAdditionalServiceDelivery
                    {
                        ServiceName = OpenFiberProvisioningConstants.CustomInstallationOFServiceName,
                        DeliveryStatus = DTO.Enums.FiberServiceAdditionalDeliveryStatus.ServiceNotEffective
                    }
                };

                if (!string.IsNullOrWhiteSpace(preparedNoticeProcessingData.RouterOFDeviceType))
                {
                    currentStep.Parameter.DeviceDeliveries = new List<DTO.OFGenericCompletionOrderNoticeDeviceDelivery>
                    {
                        new DTO.OFGenericCompletionOrderNoticeDeviceDelivery
                        {
                            DeviceType = preparedNoticeProcessingData.RouterOFDeviceType,
                            DeliveryStatus = DTO.Enums.FiberServiceAdditionalDeliveryStatus.DeviceDeliveredInstalled,
                            DeviceId = Parameter.RouterId
                        }
                    };
                }

                currentStep.Parameter.CompletionDay = Parameter.ActivationDate.Date;
                currentStep.Parameter.CompletionTime = null;
                currentStep.Parameter.CompletionResult = true;
                currentStep.Parameter.CosCode = Parameter.CosCode.ToUpperInvariant();
                currentStep.Parameter.FWe2eId = Parameter.E2eId;
                currentStep.Parameter.IsMigrationNotice = false;
                currentStep.Parameter.Note = null;
                currentStep.Parameter.NotificationDate = DateTime.Now;
                currentStep.Parameter.NotificationId = $"FW_Manual_{preparedNoticeProcessingData.OrderId}_{Guid.NewGuid()}";
                currentStep.Parameter.OrderCodeOLO = preparedNoticeProcessingData.WorkOrderCode;
                currentStep.Parameter.ResourceId = Parameter.ResourceId.ToUpperInvariant();
                currentStep.Parameter.ResultReasonCode = null;
                currentStep.Parameter.ResultReasonMessage = null;
                currentStep.Parameter.FullNotice = JsonConvert.SerializeObject(currentStep.Parameter);
            }
        }
    }
}