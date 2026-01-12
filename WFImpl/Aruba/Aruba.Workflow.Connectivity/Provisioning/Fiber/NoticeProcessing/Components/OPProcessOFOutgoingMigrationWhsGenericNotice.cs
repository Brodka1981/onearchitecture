using System;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.NoticeProcessing.Helpers;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessOFOutgoingMigrationWhsGenericNotice : OperationBase<DTO.OFOutgoingMigrationWhsGenericNotice, ReadModel.OFNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFOutgoingMigrationWhsGenericNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessOFOutgoingMigrationWhsGenericNotice(DTO.OFOutgoingMigrationWhsGenericNotice parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private OpenFiberNoticeProcessingHelper processingHelper;
        private NoticeProcessingLock processingLock;

        private DateTime processingDateUtc;
        private EventInfo eventInfo;
        private DTO.Enums.FiberServiceEventType eventType = DTO.Enums.FiberServiceEventType.UnknownMigrationOutWhsEvent;

        private ReadModel.FiberServiceMigration migrationData;
        private int? migrationId;
        private int? serviceId;
        private int? workOrderId;
        private bool isNewMigration;
        private bool isFinishedMigration;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            processingHelper = new OpenFiberNoticeProcessingHelper(deliveryReadModelInterface, deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;

            NoticeProcessingResult processingResult;
            try
            {
                migrationData = deliveryReadModelInterface.GetFiberServiceMigration(DTO.Enums.FiberServiceMigrationType.OutgoingOpenFiberPhase, Parameter.OrderCodeWholesale);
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
                migrationData = deliveryReadModelInterface.GetFiberServiceMigration(DTO.Enums.FiberServiceMigrationType.OutgoingOpenFiberPhase, Parameter.OrderCodeWholesale);
            }

            isNewMigration = migrationData == null;
            migrationId = migrationData?.MigrationId;
            serviceId = migrationData?.ServiceId;
            workOrderId = migrationData?.WorkOrderId;

            if (!serviceId.HasValue)
            {
                ReadModel.FiberServiceIdsInfo serviceIds = deliveryReadModelInterface.GetFiberServiceIds(ofResourceId: Parameter.CorCode, cosCode: "OFA", includeDismissedExternalIds: false).FirstOrDefault();
                serviceId = serviceIds?.ServiceId;
            }

            eventInfo = GetEventInfo();

            isFinishedMigration = migrationData?.WorkOrderStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationOutWhsCompleted;
        }

        private void EnsureEventAllowed()
        {
            if (isFinishedMigration && !eventInfo.IsMigrationFinished)
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_WORKORDERNOTACTIVE.AddPar(migrationData.RequestOrderCode, $" ({migrationData.WorkOrderStatus})"),
                    ofReasonMessage: MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_WORKORDERNOTACTIVE.AddPar(migrationData.RequestOrderCode, string.Empty).Message
                );
            }
        }

        private NoticeProcessingResult ProcessEvent()
        {
            if (isFinishedMigration) return NoticeProcessingResult.Success; // return success to OF, but don't process notification since we are already in this state

            DTO.FiberServiceMigration newMigrationData = GetNewMigrationData();

            DateTime? workOrderEndDateUtc = eventInfo.IsTerminatingUpdate ? (DateTime?)processingDateUtc : null;
            DateTime? completionDateUtc = eventInfo.IsMigrationFinished ? (DateTime?)GetEventDate().ToUtc() : null;

            try
            {
                deliveryModelInterface.BeginTransaction();

                if (isNewMigration)
                {
                    migrationId = deliveryModelInterface.CreateFiberServiceMigration(DTO.Enums.FiberServiceMigrationType.OutgoingOpenFiberPhase, newMigrationData, processingDateUtc);
                    workOrderId = CreateWorkOrder(workOrderEndDateUtc, completionDateUtc);

                    deliveryModelInterface.SetFiberServiceMigrationWorkOrderId(migrationId.Value, workOrderId.Value, processingDateUtc);
                }
                else
                {
                    deliveryModelInterface.UpdateFiberServiceMigration(migrationId.Value, newMigrationData, processingDateUtc);
                    deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId.Value, eventInfo.TargetWorkOrderStatus, processingDateUtc, workOrderEndDateUtc, completionDateUtc);
                }

                deliveryModelInterface.SetFiberServiceMigrationStateReason(migrationId.Value, null, null, processingDateUtc);

                if (eventInfo.IsMigrationFinished && serviceId.HasValue)
                {
                    deliveryModelInterface.SetFiberServiceMigratedOut(serviceId.Value, migrationId.Value, completionDateUtc.Value);
                    deliveryModelInterface.SetFiberServicePendingDeactivation(serviceId.Value, true);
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

        private DTO.FiberServiceMigration GetNewMigrationData()
        {
            var newMigrationData = new DTO.FiberServiceMigration
            {
                RequestOrderCode = Parameter.OrderCodeWholesale,
                RequestedOnUtc = migrationData?.RequestedOnUtc ?? processingDateUtc,
                CorCode = Parameter.CorCode,
                ServiceId = serviceId,
                OppositeOperatorCode = Parameter.OperatorCodeRecipient,
                SessionCode = migrationData?.SessionCode,
                DirectoryNumbers = migrationData?.DirectoryNumbers,
                MigrationAppointmentDate = migrationData?.MigrationAppointmentDate
            };

            if (!string.IsNullOrWhiteSpace(Parameter.SessionCode))
            {
                newMigrationData.SessionCode = Parameter.SessionCode;
            }

            if (Parameter.DirectoryNumbers != null)
            {
                newMigrationData.DirectoryNumbers = Parameter.DirectoryNumbers;
            }

            if (Parameter.EventType == DTO.OFOutgoingMigrationWhsGenericNoticeEventType.DacNotification)
            {
                newMigrationData.MigrationAppointmentDate = GetEventDate();
            }

            return newMigrationData;
        }

        private DateTime GetEventDate()
        {
            DateTime eventDay = Parameter.EventDay.Value.ToLocal().Date;
            TimeSpan eventTime = Parameter.EventTime.Value.ToLocal().TimeOfDay;

            return eventDay.Add(eventTime);
        }

        private int CreateWorkOrder(DateTime? endDateUtc, DateTime? completionDateUtc)
        {
            return deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                Type = DTO.Enums.FiberServiceWorkOrderType.MigrationOutWhs,
                OrderCodeOLO = Parameter.OrderCodeWholesale,
                FiberServiceId = serviceId,
                StartDateUtc = processingDateUtc,
                EndDateUtc = endDateUtc,
                CompletionDateUtc = completionDateUtc,
                Status = eventInfo.TargetWorkOrderStatus
            });
        }

        private NoticeProcessingOperation GetCurrentOperation(NoticeProcessingResult processingResult) => new NoticeProcessingOperation
        {
            WorkOrderId = workOrderId,
            EventType = eventType,
            ProcessingRequest = ParentWorkflow.Message,
            NotificationPayload = Parameter.FullNotice,
            NotificationId = Parameter.NotificationId,
            NotificationDateUtc = Parameter.NotificationDate.ToUtc(),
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
                case DTO.OFOutgoingMigrationWhsGenericNoticeEventType.SessionCheck:
                    return new EventInfo // T1
                    {
                        EventType = DTO.Enums.FiberServiceEventType.MigrationOutSessionCheckRequested,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.MigrationOutWhsVerifyRequested,
                        IsTerminatingUpdate = false,
                        IsMigrationFinished = false,
                        NotifyOperator = true
                    };

                case DTO.OFOutgoingMigrationWhsGenericNoticeEventType.DacNotification:
                    return new EventInfo // T4
                    {
                        EventType = DTO.Enums.FiberServiceEventType.MigrationOutDacAcquired,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.MigrationOutWhsInProgress,
                        IsTerminatingUpdate = false,
                        IsMigrationFinished = false,
                        NotifyOperator = false
                    };

                case DTO.OFOutgoingMigrationWhsGenericNoticeEventType.Cancellation:
                    return new EventInfo // T7
                    {
                        EventType = DTO.Enums.FiberServiceEventType.MigrationOutCancelled,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.MigrationOutWhsCancelled,
                        IsTerminatingUpdate = true,
                        IsMigrationFinished = false,
                        NotifyOperator = false
                    };

                case DTO.OFOutgoingMigrationWhsGenericNoticeEventType.Completion:
                    return new EventInfo // T5
                    {
                        EventType = DTO.Enums.FiberServiceEventType.MigrationOutCompleted,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.MigrationOutWhsCompleted,
                        IsTerminatingUpdate = true,
                        IsMigrationFinished = true,
                        NotifyOperator = false
                    };

                case DTO.OFOutgoingMigrationWhsGenericNoticeEventType.CompletionKO:
                    return new EventInfo // T6
                    {
                        EventType = DTO.Enums.FiberServiceEventType.MigrationOutCompleteFailed,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.MigrationOutWhsCompleteFailed,
                        IsTerminatingUpdate = true,
                        IsMigrationFinished = false,
                        NotifyOperator = false
                    };

                default:
                    throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTVALID.AddPar("EventType (EVENTO)"),
                        ofReasonCode: ReadModel.OFNoticeProcessingResultReasonCode.InvalidValueValidationError,
                        ofReasonMessage: MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTVALID.AddPar("EVENTO").Message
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
                    NotificationDate = processingDateUtc.ToLocalTime()
                });
            }
        }

        class EventInfo
        {
            public DTO.Enums.FiberServiceEventType EventType { get; set; }
            public DTO.Enums.FiberServiceWorkOrderStatus TargetWorkOrderStatus { get; set; }
            public bool IsTerminatingUpdate { get; set; }
            public bool IsMigrationFinished { get; set; }
            public bool NotifyOperator { get; set; }
        }
    }
}