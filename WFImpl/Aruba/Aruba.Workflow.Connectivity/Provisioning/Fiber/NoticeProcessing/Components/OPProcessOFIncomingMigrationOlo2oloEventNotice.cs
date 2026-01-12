using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.NoticeProcessing.Helpers;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessOFIncomingMigrationOlo2oloEventNotice : OperationBase<DTO.OFIncomingMigrationOlo2oloEventNotice, ReadModel.OFOlo2oloNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFIncomingMigrationOlo2oloEventNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessOFIncomingMigrationOlo2oloEventNotice(DTO.OFIncomingMigrationOlo2oloEventNotice parameter) : base(parameter) { }

        private static readonly ReadModel.Enums.FiberServiceWorkOrderStatus[] Olo2oloPhaseClosedStatuses =
        {
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInWhsNotStarted,
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInWhsStarted
        };

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private Olo2oloNoticeProcessingHelper processingHelper;
        private NoticeProcessingLock processingLock;

        private DateTime processingDateUtc;
        private EventInfo eventInfo;
        private DTO.Enums.FiberServiceEventType eventType = DTO.Enums.FiberServiceEventType.UnknownMigrationInO2oEvent;

        private ReadModel.FiberServiceMigration migrationData;
        private ReadModel.FiberServiceNoticeProcessingData serviceData;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            processingHelper = new Olo2oloNoticeProcessingHelper(deliveryReadModelInterface, deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;

            NoticeProcessingResult processingResult;
            try
            {
                migrationData = GetCurrentMigrationData();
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
            migrationData = deliveryReadModelInterface.GetFiberServiceMigration(migrationData.MigrationId);
            serviceData = deliveryReadModelInterface.GetFiberServiceNoticeProcessingData(migrationData.ServiceId.Value);

            eventInfo = GetEventInfo();
        }

        private void EnsureEventAllowed()
        {
        }

        private NoticeProcessingResult ProcessEvent()
        {
            if (Olo2oloPhaseClosedStatuses.Contains(migrationData.WorkOrderStatus.Value)) return NoticeProcessingResult.Success; // return success and store event, but don't make updates since this phase is already closed

            DTO.FiberServiceMigration newMigrationData = GetNewMigrationData();
            bool isWhsMigrationStarted = serviceData.ActivatingMigrationId.HasValue;

            DateTime? workOrderEndDateUtc = eventInfo.IsTerminatingUpdate ? (DateTime?)processingDateUtc : null;

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.UpdateFiberServiceMigration(migrationData.MigrationId, newMigrationData, processingDateUtc);
                deliveryModelInterface.UpdateFiberServiceWorkOrder(migrationData.WorkOrderId.Value, eventInfo.TargetWorkOrderStatus, processingDateUtc, workOrderEndDateUtc);
                deliveryModelInterface.SetFiberServiceMigrationStateReason(migrationData.MigrationId, eventInfo.StateReasonCode, eventInfo.StateReasonMessage, processingDateUtc);

                if (eventInfo.TargetServiceConnectivityStatus.HasValue && !isWhsMigrationStarted)
                {
                    deliveryModelInterface.SetFiberServiceConnectivityStatus(migrationData.ServiceId.Value, eventInfo.TargetServiceConnectivityStatus.Value);
                }
                if (eventInfo.TargetServiceInternalStatus.HasValue && !isWhsMigrationStarted)
                {
                    deliveryModelInterface.SetFiberServiceInternalStatus(migrationData.ServiceId.Value, eventInfo.TargetServiceInternalStatus.Value, processingDateUtc);
                }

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

        private ReadModel.FiberServiceMigration GetCurrentMigrationData()
        {
            ReadModel.FiberServiceMigration migrationData = deliveryReadModelInterface.GetFiberServiceMigration(DTO.Enums.FiberServiceMigrationType.IncomingOlo2oloPhase, Parameter.Olo2oloOrderCode);

            if (migrationData == null && !string.IsNullOrWhiteSpace(Parameter.CorCode) && !string.IsNullOrWhiteSpace(Parameter.CosCode))
            {
                List<ReadModel.FiberServiceMigration> matchingMigrations = deliveryReadModelInterface.GetFiberServiceMigrations(
                    migrationType: DTO.Enums.FiberServiceMigrationType.IncomingOlo2oloPhase,
                    resourceId: Parameter.CorCode
                ).Migrations
                .Where(migration => migration.CosCode == Parameter.CosCode && !migration.RequestedOnUtc.HasValue)
                .ToList();

                if (matchingMigrations.Count == 1)
                {
                    migrationData = matchingMigrations[0];
                }
            }

            if (migrationData == null)
            {
                throw new Olo2oloNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_MIGRATIONNOTEXIST.AddPar(Parameter.Olo2oloOrderCode));
            }

            return migrationData;
        }

        private DTO.FiberServiceMigration GetNewMigrationData()
        {
            var newMigrationData = new DTO.FiberServiceMigration
            {
                RequestOrderCode = Parameter.Olo2oloOrderCode,
                RequestedOnUtc = migrationData.RequestedOnUtc ?? Parameter.RequestDate ?? processingDateUtc,
                CowCode = migrationData.CowCode,
                CorCode = migrationData.CorCode,
                CosCode = migrationData.CosCode,
                MigrationCodeChecksum = migrationData.MigrationCodeChecksum,
                OrderId = migrationData.OrderId,
                ServiceId = migrationData.ServiceId,
                OppositeOperatorCode = migrationData.OppositeOperatorCode,
                OppositeOperatorName = migrationData.OppositeOperatorName,
                SessionCode = migrationData.SessionCode,
                DirectoryNumbers = migrationData.DirectoryNumbers,
                VerificationDeadlineOnUtc = migrationData.VerificationDeadlineOnUtc
            };

            if (!string.IsNullOrWhiteSpace(Parameter.DonatorOloCode))
            {
                newMigrationData.OppositeOperatorCode = Parameter.DonatorOloCode;
            }

            if (!string.IsNullOrWhiteSpace(Parameter.DonatorName))
            {
                newMigrationData.OppositeOperatorName = Parameter.DonatorName;
            }

            if (!string.IsNullOrWhiteSpace(Parameter.SessionCode))
            {
                newMigrationData.SessionCode = Parameter.SessionCode;
            }

            if (Parameter.WaitingEndDate.HasValue)
            {
                newMigrationData.VerificationDeadlineOnUtc = Parameter.WaitingEndDate.Value;
            }

            // if management (manual) verification on the other party side results in success, then the next phase of migration can start immediately
            if (eventInfo.EventType == DTO.Enums.FiberServiceEventType.MigrationInManagementCheckPassed && !Parameter.WaitingEndDate.HasValue && (!newMigrationData.VerificationDeadlineOnUtc.HasValue || newMigrationData.VerificationDeadlineOnUtc >= DateTime.Today))
            {
                newMigrationData.VerificationDeadlineOnUtc = DateTime.Today;
            }

            return newMigrationData;
        }

        private NoticeProcessingOperation GetCurrentOperation(NoticeProcessingResult processingResult) => new NoticeProcessingOperation
        {
            WorkOrderId = migrationData?.WorkOrderId,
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
                case DTO.OFIncomingMigrationOlo2oloEventNoticeEventType.FormalVerification:
                    bool isFormalPassed = Parameter.RequestStatus == DTO.OFIncomingMigrationOlo2oloEventNoticeRequestStatus.OK;

                    return new EventInfo
                    {
                        EventType = isFormalPassed ? DTO.Enums.FiberServiceEventType.MigrationInFormalCheckPassed : DTO.Enums.FiberServiceEventType.MigrationInFormalCheckFailed,
                        TargetWorkOrderStatus = isFormalPassed ? DTO.Enums.FiberServiceWorkOrderStatus.MigrationInO2oFormalVerifyCompleted : DTO.Enums.FiberServiceWorkOrderStatus.MigrationInO2oFormalVerifyFailed,
                        StateReasonCode = !isFormalPassed ? Parameter.StatusReasonCode : null,
                        StateReasonMessage = !isFormalPassed ? Parameter.StatusReasonMessage : null,
                        TargetServiceConnectivityStatus = DTO.Enums.ConnectivityServiceStatus.Activating,
                        TargetServiceInternalStatus = isFormalPassed ? DTO.Enums.ServiceStatus.Activating : DTO.Enums.ServiceStatus.ActivatingError,
                        IsTerminatingUpdate = !isFormalPassed,
                        NotifyOperator = !isFormalPassed
                    };

                case DTO.OFIncomingMigrationOlo2oloEventNoticeEventType.ManagementVerification:
                    bool isMgmtPassed = Parameter.RequestStatus == DTO.OFIncomingMigrationOlo2oloEventNoticeRequestStatus.OK;

                    return new EventInfo
                    {
                        EventType = isMgmtPassed ? DTO.Enums.FiberServiceEventType.MigrationInManagementCheckPassed : DTO.Enums.FiberServiceEventType.MigrationInManagementCheckFailed,
                        TargetWorkOrderStatus = isMgmtPassed ? DTO.Enums.FiberServiceWorkOrderStatus.MigrationInO2oMgmtVerifyCompleted : DTO.Enums.FiberServiceWorkOrderStatus.MigrationInO2oMgmtVerifyFailed,
                        StateReasonCode = !isMgmtPassed ? Parameter.StatusReasonCode : null,
                        StateReasonMessage = !isMgmtPassed ? Parameter.StatusReasonMessage : null,
                        TargetServiceConnectivityStatus = DTO.Enums.ConnectivityServiceStatus.Activating,
                        TargetServiceInternalStatus = isMgmtPassed ? DTO.Enums.ServiceStatus.Activating : DTO.Enums.ServiceStatus.ActivatingError,
                        IsTerminatingUpdate = !isMgmtPassed,
                        NotifyOperator = !isMgmtPassed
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
                    MigrationId = migrationData.MigrationId,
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
            public DTO.Enums.ConnectivityServiceStatus? TargetServiceConnectivityStatus { get; set; }
            public DTO.Enums.ServiceStatus? TargetServiceInternalStatus { get; set; }
            public string StateReasonCode { get; set; }
            public string StateReasonMessage { get; set; }
            public bool IsTerminatingUpdate { get; set; }
            public bool NotifyOperator { get; set; }
        }
    }
}