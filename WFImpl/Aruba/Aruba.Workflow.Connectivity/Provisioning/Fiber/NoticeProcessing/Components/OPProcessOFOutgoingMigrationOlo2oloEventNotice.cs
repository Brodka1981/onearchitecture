using System;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.NoticeProcessing.Helpers;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessOFOutgoingMigrationOlo2oloEventNotice : OperationBase<DTO.OFOutgoingMigrationOlo2oloEventNotice, ReadModel.OFOlo2oloNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFOutgoingMigrationOlo2oloEventNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessOFOutgoingMigrationOlo2oloEventNotice(DTO.OFOutgoingMigrationOlo2oloEventNotice parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private Olo2oloNoticeProcessingHelper processingHelper;
        private NoticeProcessingLock processingLock;

        private DateTime processingDateUtc;
        private EventInfo eventInfo;
        private DTO.Enums.FiberServiceEventType eventType = DTO.Enums.FiberServiceEventType.UnknownMigrationOutO2oEvent;

        private ReadModel.FiberServiceMigration migrationData;
        private int? migrationId;
        private int? serviceId;
        private int? workOrderId;
        private bool isNewMigration;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            processingHelper = new Olo2oloNoticeProcessingHelper(deliveryReadModelInterface, deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;

            NoticeProcessingResult processingResult;
            try
            {
                migrationData = deliveryReadModelInterface.GetFiberServiceMigration(DTO.Enums.FiberServiceMigrationType.OutgoingOlo2oloPhase, Parameter.Olo2oloOrderCode);
                workOrderId = migrationData?.WorkOrderId;
                eventType = GetEventInfo().EventType;
                processingLock = processingHelper.SetProcessingLock(NoticeProcessingLock.Create(migrationData));

                SetProcessingContext();
                EnsureEventAllowed();

                processingResult = ProcessEvent();

                SendNotification();
            }
            catch (Exception ex)
            {
                processingResult = processingHelper.GetErrorResult(ex);
            }

            Result = processingHelper.StoreAndGetResult(GetCurrentOperation(processingResult));

            processingLock?.Release();

            processingResult.EnsureSuccess();
        }

        private void SetProcessingContext()
        {
            if (processingLock != null)
            {
                // reload data after acquiring lock
                migrationData = deliveryReadModelInterface.GetFiberServiceMigration(DTO.Enums.FiberServiceMigrationType.OutgoingOlo2oloPhase, Parameter.Olo2oloOrderCode);
            }

            isNewMigration = migrationData == null;
            migrationId = migrationData?.MigrationId;
            serviceId = migrationData?.ServiceId;
            workOrderId = migrationData?.WorkOrderId;

            if (!serviceId.HasValue)
            {
                ReadModel.FiberServiceIdsInfo serviceIds = deliveryReadModelInterface.GetFiberServiceIds(ofResourceId: Parameter.CorCode, cosCode: Parameter.CosCode, includeDismissedExternalIds: false).FirstOrDefault();
                serviceId = serviceIds?.ServiceId;
            }

            eventInfo = GetEventInfo();
        }

        private void EnsureEventAllowed()
        {
        }

        private NoticeProcessingResult ProcessEvent()
        {
            DTO.FiberServiceMigration newMigrationData = GetNewMigrationData();

            DateTime? workOrderEndDateUtc = eventInfo.IsTerminatingUpdate ? (DateTime?)processingDateUtc : null;

            try
            {
                deliveryModelInterface.BeginTransaction();

                if (isNewMigration)
                {
                    migrationId = deliveryModelInterface.CreateFiberServiceMigration(DTO.Enums.FiberServiceMigrationType.OutgoingOlo2oloPhase, newMigrationData, processingDateUtc);
                    workOrderId = CreateWorkOrder(workOrderEndDateUtc);

                    deliveryModelInterface.SetFiberServiceMigrationWorkOrderId(migrationId.Value, workOrderId.Value, processingDateUtc);
                }
                else
                {
                    deliveryModelInterface.UpdateFiberServiceMigration(migrationId.Value, newMigrationData, processingDateUtc);
                    deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId.Value, eventInfo.TargetWorkOrderStatus, processingDateUtc, workOrderEndDateUtc);
                }

                deliveryModelInterface.SetFiberServiceMigrationStateReason(migrationId.Value, eventInfo.StateReasonCode, eventInfo.StateReasonMessage, processingDateUtc);

                processingHelper.StoreOperation(GetCurrentOperation(NoticeProcessingResult.Success));

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }

            return NoticeProcessingResult.SuccessAndStored;
        }

        private DTO.FiberServiceMigration GetNewMigrationData()
        {
            var newMigrationData = new DTO.FiberServiceMigration
            {
                RequestOrderCode = Parameter.Olo2oloOrderCode,
                RequestedOnUtc = migrationData?.RequestedOnUtc ?? Parameter.RequestDate ?? processingDateUtc,
                CorCode = Parameter.CorCode,
                CosCode = migrationData?.CosCode,
                ServiceId = serviceId,
                OppositeOperatorCode = migrationData?.OppositeOperatorCode,
                OppositeOperatorName = migrationData?.OppositeOperatorName,
                SessionCode = migrationData?.SessionCode,
                DirectoryNumbers = migrationData?.DirectoryNumbers,
                VerificationDeadlineOnUtc = migrationData?.VerificationDeadlineOnUtc
            };

            if (!string.IsNullOrWhiteSpace(Parameter.CosCode))
            {
                newMigrationData.CosCode = Parameter.CosCode;
            }

            if (!string.IsNullOrWhiteSpace(Parameter.RecipientOperatorCode))
            {
                newMigrationData.OppositeOperatorCode = Parameter.RecipientOperatorCode;
            }

            if (!string.IsNullOrWhiteSpace(Parameter.RecipientName))
            {
                newMigrationData.OppositeOperatorName = Parameter.RecipientName;
            }

            if (!string.IsNullOrWhiteSpace(Parameter.SessionCode))
            {
                newMigrationData.SessionCode = Parameter.SessionCode;
            }

            if (Parameter.DirectoryNumbers != null)
            {
                newMigrationData.DirectoryNumbers = Parameter.DirectoryNumbers;
            }

            if (Parameter.WaitingEndDate.HasValue)
            {
                newMigrationData.VerificationDeadlineOnUtc = Parameter.WaitingEndDate.Value;
            }

            return newMigrationData;
        }

        private int CreateWorkOrder(DateTime? endDateUtc)
        {
            return deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                Type = DTO.Enums.FiberServiceWorkOrderType.MigrationOutO2o,
                OrderCodeOLO = Parameter.Olo2oloOrderCode,
                FiberServiceId = serviceId,
                StartDateUtc = processingDateUtc,
                EndDateUtc = endDateUtc,
                Status = eventInfo.TargetWorkOrderStatus
            });
        }

        private NoticeProcessingOperation GetCurrentOperation(NoticeProcessingResult processingResult) => new NoticeProcessingOperation
        {
            WorkOrderId = workOrderId,
            EventType = eventType,
            ProcessingRequest = ParentWorkflow.Message,
            NotificationPayload = Parameter,
            NotificationId = null,
            NotificationDateUtc = processingDateUtc,
            NotificationReasonCode = eventInfo?.StateReasonCode,
            NotificationReasonMessage = eventInfo?.StateReasonMessage,
            ProcessingDateUtc = processingDateUtc,
            ProcessingResult = processingResult
        };

        public override void Reverse()
        {
            processingLock?.Release();
        }

        private EventInfo GetEventInfo()
        {
            switch (Parameter.EventType)
            {
                case DTO.OFOutgoingMigrationOlo2oloEventNoticeEventType.NewRequest:
                    return new EventInfo
                    {
                        EventType = DTO.Enums.FiberServiceEventType.MigrationOutRequestReceived,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.MigrationOutO2oStarted,
                        IsTerminatingUpdate = false,
                        NotifyOperator = true
                    };

                case DTO.OFOutgoingMigrationOlo2oloEventNoticeEventType.FormalVerification:
                    bool isPassed = Parameter.FormalErrorStatus == DTO.OFOutgoingMigrationOlo2oloEventNoticeFormalErrorStatus.No;

                    return new EventInfo
                    {
                        EventType = isPassed ? DTO.Enums.FiberServiceEventType.MigrationOutFormalCheckPassed : DTO.Enums.FiberServiceEventType.MigrationOutFormalCheckFailed,
                        TargetWorkOrderStatus = isPassed ? DTO.Enums.FiberServiceWorkOrderStatus.MigrationOutO2oMgmtVerifyRequested : DTO.Enums.FiberServiceWorkOrderStatus.MigrationOutO2oFormalVerifyFailed,
                        StateReasonCode = !isPassed ? Parameter.FormalErrorCode : null,
                        StateReasonMessage = !isPassed ? Parameter.FormalErrorMessage : null,
                        IsTerminatingUpdate = false,
                        NotifyOperator = false
                    };

                case DTO.OFOutgoingMigrationOlo2oloEventNoticeEventType.Interruption:
                    return new EventInfo
                    {
                        EventType = DTO.Enums.FiberServiceEventType.MigrationOutCancelled,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.MigrationOutO2oCancelled,
                        IsTerminatingUpdate = true,
                        NotifyOperator = false
                    };

                default:
                    throw new Olo2oloNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTVALID.AddPar("EventType (tipo_comunicazione)"),
                        o2oReasonCode: ReadModel.OFOlo2oloNoticeProcessingResultReasonCode.FormalValidationError,
                        o2oReasonMessage: MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTVALID.AddPar("tipo_comunicazione").Message
                    );
            }
        }

        private void SendNotification()
        {
            if (eventInfo.NotifyOperator)
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberMigrationEventToOperator", new DTO.FiberMigrationEventOperatorNotification
                {
                    MigrationId = migrationId.Value,
                    EventType = eventInfo.EventType,
                    NotificationDate = processingDateUtc.ToLocalTime(),
                    ReasonMessage = eventInfo.StateReasonMessage
                });
            }
        }

        class EventInfo
        {
            public DTO.Enums.FiberServiceEventType EventType { get; set; }
            public DTO.Enums.FiberServiceWorkOrderStatus TargetWorkOrderStatus { get; set; }
            public string StateReasonCode { get; set; }
            public string StateReasonMessage { get; set; }
            public bool IsTerminatingUpdate { get; set; }
            public bool NotifyOperator { get; set; }
        }
    }
}