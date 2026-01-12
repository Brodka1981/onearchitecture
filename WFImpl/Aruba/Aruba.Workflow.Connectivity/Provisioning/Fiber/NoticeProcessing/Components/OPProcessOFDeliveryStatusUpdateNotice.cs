using System;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.EmptyIntervention.Operations;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.NoticeProcessing.Helpers;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessOFDeliveryStatusUpdateNotice : OperationBase<DTO.OFGenericStatusUpdateNotice, ReadModel.OFNoticeProcessingResult, NullWorkflowOperationValidator<DTO.OFGenericStatusUpdateNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessOFDeliveryStatusUpdateNotice(DTO.OFGenericStatusUpdateNotice parameter) : base(parameter) { }

        private static readonly ReadModel.Enums.FiberServiceWorkOrderStatus[] AllowedClosedWorkOrderStatuses = new[] {
            // closed (terminated) work order cannot be updated anymore by default
            // this list is used to add exceptions to this rule
            ReadModel.Enums.FiberServiceWorkOrderStatus.DeactivationCompleted
        };

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private IavHelper iavHelper;
        private OpenFiberNoticeProcessingHelper processingHelper;
        private NoticeProcessingLock processingLock;

        private DateTime processingDateUtc;
        private int serviceId;
        private ReadModel.FiberServiceWorkOrder workOrder;
        private ReadModel.FiberServiceNoticeProcessingData serviceData;
        private StatusUpdateInfo statusUpdateInfo;
        private DTO.Enums.FiberServiceEventType eventType = DTO.Enums.FiberServiceEventType.UnknownStatusUpdateEvent;
        private ReadModel.FiberServiceEmptyInterventionPin iavPin;
        private ReadModel.FiberService fiberService;

        private bool isFinalNotificationRetry;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            processingHelper = new OpenFiberNoticeProcessingHelper(deliveryReadModelInterface, deliveryModelInterface);
            iavHelper = new IavHelper(deliveryReadModelInterface, deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;

            NoticeProcessingResult processingResult;
            try
            {
                workOrder = processingHelper.GetWorkOrder(Parameter.OrderCodeOLO);
                serviceId = workOrder.GetServiceId();
                eventType = GetEventType();
                processingLock = processingHelper.SetProcessingLock(NoticeProcessingLock.Create(workOrder));

                SetProcessingContext();
                EnsureStatusUpdateAllowed();

                processingResult = ProcessStatusUpdate();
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
            workOrder = processingHelper.GetWorkOrder(Parameter.OrderCodeOLO);
            serviceData = deliveryReadModelInterface.GetFiberServiceNoticeProcessingData(serviceId);
            fiberService = deliveryReadModelInterface.GetFiberService(serviceId);
            
            statusUpdateInfo = GetStatusUpdateInfo();

            iavPin = deliveryReadModelInterface.FiberServiceEmptyInterventionGetPins(orderCodeOLO: workOrder.OrderCodeOLO, pin: Parameter.PinCode)
                .FirstOrDefault();

            isFinalNotificationRetry = statusUpdateInfo.IsTerminatingUpdate && (int)workOrder.Status == (int)statusUpdateInfo.TargetWorkOrderStatus;
        }

        private void EnsureStatusUpdateAllowed()
        {
            if (statusUpdateInfo.WorkOrderType != workOrder.Type)
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_STATUSUPDATENOTALLOWED.AddPar(Parameter.NewStatus, workOrder.OrderCodeOLO, workOrder.Type.ToString()));
            }

            if (statusUpdateInfo.WorkOrderType == ReadModel.Enums.FiberServiceWorkOrderType.Activation)
            {
                if (Parameter.IsMigrationNotice && !serviceData.ActivationType.IsMigration())
                {
                    throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_MIGRATIONNOTICENOTALLOWED.AddPar("WHS_StatusUpdateMig", workOrder.OrderCodeOLO));
                }

                if (!Parameter.IsMigrationNotice && serviceData.ActivationType.IsMigration())
                {
                    throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_ACTIVATIONNOTICENOTALLOWED.AddPar("OF_StatusUpdate", workOrder.OrderCodeOLO));
                }
            }

            if (workOrder.IsClosed && !isFinalNotificationRetry && !AllowedClosedWorkOrderStatuses.Contains(workOrder.Status))
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_WORKORDERNOTACTIVE.AddPar(workOrder.OrderCodeOLO, $" ({workOrder.Status})"),
                    ofReasonMessage: MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_WORKORDERNOTACTIVE.AddPar(workOrder.OrderCodeOLO, string.Empty).Message
                );
            }
        }

        private NoticeProcessingResult ProcessStatusUpdate()
        {
            if (workOrder.IsClosed && isFinalNotificationRetry) return NoticeProcessingResult.Success; // return success to OF, but don't process notification since we are already in this state

            if (ContainsServiceId)
            {
                EnsureOFServiceIdUniqueness();
            }

            ActivationAppointmentInfo newActivationAppointment = null;
            if (CanContainReschedule)
            {
                newActivationAppointment = GetNewActivationAppointment();
            }

            if (newActivationAppointment == null && Parameter.NewStatus == DTO.OFGenericStatusUpdateNoticeStatus.Suspended)
            {
                newActivationAppointment = GetSuspendedActivationAppointment();
            }

            DateTime? workOrderEndDateUtc = statusUpdateInfo.IsTerminatingUpdate ? (DateTime?)processingDateUtc : null;

            try
            {
                deliveryModelInterface.BeginTransaction();

                if (!IsMigrationKit)
                {
                    deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrder.WorkOrderId, statusUpdateInfo.TargetWorkOrderStatus, processingDateUtc, workOrder.IsClosed ? workOrder.EndDateUtc : workOrderEndDateUtc);

                    if (statusUpdateInfo.TargetServiceConnectivityStatus.HasValue)
                    {
                        deliveryModelInterface.SetFiberServiceConnectivityStatus(serviceId, statusUpdateInfo.TargetServiceConnectivityStatus.Value);
                    }

                    if (statusUpdateInfo.TargetServiceInternalStatus.HasValue)
                    {
                        deliveryModelInterface.SetFiberServiceInternalStatus(serviceId, statusUpdateInfo.TargetServiceInternalStatus.Value, processingDateUtc);
                    }

                    if (newActivationAppointment != null)
                    {
                        deliveryModelInterface.SetFiberServiceActivationAppointmentDate(serviceId, newActivationAppointment.Date, newActivationAppointment.Status);
                    }

                    if (!string.IsNullOrEmpty(Parameter.OrderCodeWHS))
                    {
                        deliveryModelInterface.SetFiberServiceWorkOrderOrderCodeWhs(workOrder.WorkOrderId, Parameter.OrderCodeWHS);
                    }

                    if (ContainsServiceId)
                    {
                        ProcessServiceId();
                    }

                    if (statusUpdateInfo.WorkOrderType == ReadModel.Enums.FiberServiceWorkOrderType.Activation && statusUpdateInfo.IsTerminatingUpdate)
                    {
                        ResetActivationState();
                    }

                    if (statusUpdateInfo.WorkOrderType == ReadModel.Enums.FiberServiceWorkOrderType.Deactivation)
                    {
                        // we received notification from OF so stop any pending retries
                        ClearPendingDeactivations();
                    }

                    var operationId = processingHelper.StoreOperation(GetCurrentOperation(NoticeProcessingResult.Success));
                    ProcessIav(operationId.Value);

                    SendNotifications(newActivationAppointment);
                }
                else
                {
                    ProcessMigrationKit();
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }

            return NoticeProcessingResult.SuccessAndStored;
        }

        private ActivationAppointmentInfo GetNewActivationAppointment()
        {
            ActivationAppointmentInfo appointment = null;

            if (Parameter.NewActivationAppointmentDay.HasValue || Parameter.NewActivationAppointmentTime.HasValue)
            {
                DateTime day = Parameter.NewActivationAppointmentDay.HasValue
                    ? Parameter.NewActivationAppointmentDay.Value.ToLocal().Date
                    : serviceData.ActivationAppointmentDate.Date;

                TimeSpan time = Parameter.NewActivationAppointmentTime.HasValue
                    ? Parameter.NewActivationAppointmentTime.Value.ToLocal().TimeOfDay
                    : serviceData.ActivationAppointmentDate.TimeOfDay;

                appointment = new ActivationAppointmentInfo
                {
                    Date = day.Add(time),
                    Status = Parameter.IsMigrationNotice
                        ? DTO.Enums.FiberServiceActivationAppointmentStatus.MigrationConfirmed
                        : DTO.Enums.FiberServiceActivationAppointmentStatus.DeliveryConfirmed
                };
            }

            return appointment;
        }

        private ActivationAppointmentInfo GetSuspendedActivationAppointment()
        {
            // DAC should be back to not confirmed state when activation is suspended
            return new ActivationAppointmentInfo
            {
                Date = serviceData.ActivationAppointmentDate,
                Status = Parameter.IsMigrationNotice
                    ? DTO.Enums.FiberServiceActivationAppointmentStatus.MigrationNotConfirmed
                    : DTO.Enums.FiberServiceActivationAppointmentStatus.DeliveryNotConfirmed
            };
        }

        private bool IsResumeNotification => (Parameter.NewStatus == DTO.OFGenericStatusUpdateNoticeStatus.Acquired || Parameter.NewStatus == DTO.OFGenericStatusUpdateNoticeStatus.Accepted)
            && Parameter.UnsuspensionFlag;

        private bool ContainsServiceId => Parameter.NewStatus == DTO.OFGenericStatusUpdateNoticeStatus.Accepted && !IsResumeNotification;

        private bool CanContainReschedule => Parameter.IsMigrationNotice
            ? Parameter.NewStatus == DTO.OFGenericStatusUpdateNoticeStatus.Accepted || Parameter.NewStatus == DTO.OFGenericStatusUpdateNoticeStatus.Suspended
            : Parameter.NewStatus == DTO.OFGenericStatusUpdateNoticeStatus.Suspended || IsResumeNotification;

        private bool IsMigrationKit => (Parameter.NewStatus == DTO.OFGenericStatusUpdateNoticeStatus.Modified || Parameter.NewStatus == DTO.OFGenericStatusUpdateNoticeStatus.ModificationKO)
            && workOrder.Type == ReadModel.Enums.FiberServiceWorkOrderType.MigrationKit;

        private void EnsureOFServiceIdUniqueness()
        {
            if (deliveryReadModelInterface.GetFiberServiceIds(ofServiceId: Parameter.ServiceId, includeDismissedExternalIds: false).Any(srv => srv.ServiceId != serviceId))
            {
                throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTUNIQUE.AddPar("OFServiceId (ID_SERVIZIO)"),
                    ofReasonCode: ReadModel.OFNoticeProcessingResultReasonCode.InvalidValueValidationError,
                    ofReasonMessage: MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTUNIQUE.AddPar("ID_SERVIZIO").Message
                );
            }
        }

        private void ProcessServiceId()
        {
            if (workOrder.OFServiceId != null) return; // if OFServiceId is already present, then it means that this is a retry notification - we don't want to start Radius and ACS processing once again in this case

            deliveryModelInterface.SetFiberServiceOFServiceId(serviceId, Parameter.ServiceId);
            deliveryModelInterface.SetFiberServiceWorkOrderOFServiceId(workOrder.WorkOrderId, Parameter.ServiceId);
            deliveryModelInterface.SetFiberServiceWorkOrderRadiusProcessed(workOrder.WorkOrderId, false); // set Radius activation pending
            deliveryModelInterface.SetFiberServiceWorkOrderAcsProcessed(workOrder.WorkOrderId, false); // set ACS activation pending
        }

        private void ResetActivationState()
        {
            deliveryModelInterface.SetFiberServiceActivationAppointmentDate(serviceId, serviceData.ActivationAppointmentDate, ActivationAppointmentDateUtility.GetInitialStatus(Parameter.IsMigrationNotice));
            deliveryModelInterface.SetFiberServiceOFServiceId(serviceId, null);
        }

        private void ClearPendingDeactivations()
        {
            deliveryModelInterface.SetFiberServiceAutoDeactivationRequest(serviceId, false);
            deliveryModelInterface.SetFiberServicePendingDeactivation(serviceId, false);
        }

        private void ProcessIav(int operationId)
        {
            if (fiberService.Provider != ReadModel.Enums.FiberServiceProvider.OpenFiber)
            {
                return;
            }
        
            int? iavPinId = null;

            if (statusUpdateInfo.EventType == DTO.Enums.FiberServiceEventType.ActivationSuspended
                && iavHelper.IsReasonCodeForSuspension(Parameter.StatusReasonCode))
            {
                if (iavPin != null)
                {
                    if (iavPin.FiberServiceEmptyInterventionStatusId == ReadModel.Enums.FiberServiceEmptyInterventionPinStatuses.ToBeVerified)
                    {
                        return;
                    }
                    
                    iavPinId = iavPin.FiberServiceEmptyInterventionId;
                    if (iavHelper.IsReasonCodeForSuspensionNotBillable(Parameter.StatusReasonCode))
                    {
                        deliveryModelInterface.FiberServiceEmptyInterventionUpdateStatus(iavPinId.Value, DTO.Enums.FiberServiceEmptyInterventionPinStatuses.NotBillable);
                    }
                    else if (iavPin.FiberServiceEmptyInterventionStatusId == ReadModel.Enums.FiberServiceEmptyInterventionPinStatuses.WaitingNotification)
                    {
                        deliveryModelInterface.FiberServiceEmptyInterventionUpdateStatus(iavPinId.Value, DTO.Enums.FiberServiceEmptyInterventionPinStatuses.Valid);
                    }
                }
                else if (!string.IsNullOrEmpty(Parameter.PinCode))
                {
                    var creationDateUtc = Parameter.NewActivationAppointmentDay.HasValue
                        ? Parameter.NewActivationAppointmentDay.Value
                        : Parameter.NotificationDate;
                    
                    iavPinId = deliveryModelInterface.FiberServiceEmptyInterventionInsertPin(workOrder.WorkOrderId, Parameter.PinCode,
                        IavHelper.PinIncongruentReason, DTO.Enums.FiberServiceEmptyInterventionPinStatuses.NotHandled,
                        creationDateUtc, IavHelper.SystemUser);
                }
            }

            if (iavPinId.HasValue)
            {
                deliveryModelInterface.FiberServiceEmptyInterventionUpdateOperation(iavPinId.Value, operationId);
            }
        }

        private void ProcessMigrationKit()
        {
            if (workOrder.Status != ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationKitModificationStarted)
                return;

            var targetWorkOrderStatus = Parameter.NewStatus == DTO.OFGenericStatusUpdateNoticeStatus.Modified
                ? DTO.Enums.FiberServiceWorkOrderStatus.MigrationKitModificationCompleted
                : DTO.Enums.FiberServiceWorkOrderStatus.MigrationKitModificationFailed;

            deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrder.WorkOrderId, targetWorkOrderStatus, processingDateUtc);
            if (targetWorkOrderStatus == DTO.Enums.FiberServiceWorkOrderStatus.MigrationKitModificationCompleted)
                processingHelper.StoreOperation(GetCurrentOperation(NoticeProcessingResult.Success));
            else
                processingHelper.StoreOperation(GetCurrentOperation(new NoticeProcessingResult(
                MessageCodesConnectivity.ERR_CONNECTIVITY_MIGRATIONKIT_OPENFIBERNOTICE_PROCESSINGFAILURE.AddPar(serviceId),
                Parameter.StatusReasonMessage,
                Parameter.StatusReasonCode)));
        }

        private NoticeProcessingOperation GetCurrentOperation(NoticeProcessingResult processingResult) => new NoticeProcessingOperation
        {
            WorkOrderId = workOrder?.WorkOrderId,
            EventType = eventType,
            ProcessingRequest = ParentWorkflow.Message,
            NotificationPayload = Parameter.FullNotice,
            NotificationId = Parameter.NotificationId,
            NotificationDateUtc = Parameter.NotificationDate.ToUtc(),
            NotificationReasonCode = Parameter.StatusReasonCode,
            NotificationReasonMessage = Parameter.StatusReasonMessage,
            ProcessingDateUtc = processingDateUtc,
            ProcessingResult = processingResult
        };

        public override void Reverse()
        {
            processingLock?.Release();
        }

        private StatusUpdateInfo GetStatusUpdateInfo()
        {
            switch (Parameter.NewStatus)
            {
                case DTO.OFGenericStatusUpdateNoticeStatus.Acquired:
                    return new StatusUpdateInfo // T3 / T11
                    {
                        EventType = IsResumeNotification ? DTO.Enums.FiberServiceEventType.ActivationResumed : DTO.Enums.FiberServiceEventType.ActivationAcquired,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.ActivationAcquired,
                        TargetServiceConnectivityStatus = DTO.Enums.ConnectivityServiceStatus.Activating,
                        TargetServiceInternalStatus = DTO.Enums.ServiceStatus.Activating,
                        IsTerminatingUpdate = false,
                        WorkOrderType = ReadModel.Enums.FiberServiceWorkOrderType.Activation,
                        NotifyOperator = false,
                        NotifyCustomer = false
                    };

                case DTO.OFGenericStatusUpdateNoticeStatus.AcquisitionKO:
                    return new StatusUpdateInfo // T2
                    {
                        EventType = DTO.Enums.FiberServiceEventType.ActivationAcquireFailed,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.ActivationAcquireFailed,
                        TargetServiceConnectivityStatus = DTO.Enums.ConnectivityServiceStatus.Activating,
                        TargetServiceInternalStatus = DTO.Enums.ServiceStatus.ActivatingError,
                        IsTerminatingUpdate = true,
                        WorkOrderType = ReadModel.Enums.FiberServiceWorkOrderType.Activation,
                        NotifyOperator = true,
                        NotifyCustomer = false
                    };

                case DTO.OFGenericStatusUpdateNoticeStatus.Accepted:
                    return new StatusUpdateInfo // T4 / T12
                    {
                        EventType = IsResumeNotification ? DTO.Enums.FiberServiceEventType.ActivationResumed : DTO.Enums.FiberServiceEventType.ActivationAccepted,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.ActivationAccepted,
                        TargetServiceConnectivityStatus = DTO.Enums.ConnectivityServiceStatus.Activating,
                        TargetServiceInternalStatus = DTO.Enums.ServiceStatus.Activating,
                        IsTerminatingUpdate = false,
                        WorkOrderType = ReadModel.Enums.FiberServiceWorkOrderType.Activation,
                        NotifyOperator = false,
                        NotifyCustomer = false
                    };

                case DTO.OFGenericStatusUpdateNoticeStatus.AcceptationKO:
                    return new StatusUpdateInfo // T6
                    {
                        EventType = DTO.Enums.FiberServiceEventType.ActivationAcceptFailed,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.ActivationAcceptFailed,
                        TargetServiceConnectivityStatus = DTO.Enums.ConnectivityServiceStatus.Activating,
                        TargetServiceInternalStatus = DTO.Enums.ServiceStatus.ActivatingError,
                        IsTerminatingUpdate = true,
                        WorkOrderType = ReadModel.Enums.FiberServiceWorkOrderType.Activation,
                        NotifyOperator = true,
                        NotifyCustomer = false
                    };

                case DTO.OFGenericStatusUpdateNoticeStatus.Suspended:
                    DTO.Enums.FiberServiceWorkOrderStatus targetWorkOrderStatus;
                    if (workOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcquired || workOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcquireSuspended)
                    {
                        targetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.ActivationAcquireSuspended;
                    }
                    else if (workOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAccepted || workOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptSuspended)
                    {
                        targetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.ActivationAcceptSuspended;
                    }
                    else
                    {
                        if (workOrder.OFServiceId != null)
                        {
                            targetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.ActivationAcceptSuspended;
                        }
                        else
                        {
                            targetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.ActivationAcquireSuspended;
                        }
                    }

                    return new StatusUpdateInfo // T9 / T13
                    {
                        EventType = DTO.Enums.FiberServiceEventType.ActivationSuspended,
                        TargetWorkOrderStatus = targetWorkOrderStatus,
                        TargetServiceConnectivityStatus = DTO.Enums.ConnectivityServiceStatus.ActivationSuspended,
                        TargetServiceInternalStatus = DTO.Enums.ServiceStatus.ActivationSuspension,
                        IsTerminatingUpdate = false,
                        WorkOrderType = ReadModel.Enums.FiberServiceWorkOrderType.Activation,
                        NotifyOperator = true,
                        NotifyCustomer = true
                    };

                case DTO.OFGenericStatusUpdateNoticeStatus.Cancelled:
                    return new StatusUpdateInfo // T8
                    {
                        EventType = DTO.Enums.FiberServiceEventType.ActivationCancelled,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.ActivationCancelled,
                        TargetServiceConnectivityStatus = DTO.Enums.ConnectivityServiceStatus.ActivationCancelled,
                        TargetServiceInternalStatus = DTO.Enums.ServiceStatus.ActivationCanceled,
                        IsTerminatingUpdate = true,
                        WorkOrderType = ReadModel.Enums.FiberServiceWorkOrderType.Activation,
                        NotifyOperator = false,
                        NotifyCustomer = true
                    };

                case DTO.OFGenericStatusUpdateNoticeStatus.Deactivated:
                    return new StatusUpdateInfo
                    {
                        EventType = DTO.Enums.FiberServiceEventType.LineDeactivated,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.DeactivationCompleted,
                        TargetServiceConnectivityStatus = null,
                        TargetServiceInternalStatus = null,
                        IsTerminatingUpdate = true,
                        WorkOrderType = ReadModel.Enums.FiberServiceWorkOrderType.Deactivation,
                        NotifyOperator = false,
                        NotifyCustomer = false
                    };

                case DTO.OFGenericStatusUpdateNoticeStatus.DeactivationKO:
                    return new StatusUpdateInfo
                    {
                        EventType = DTO.Enums.FiberServiceEventType.LineDeactivationFailed,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.DeactivationFailed,
                        TargetServiceConnectivityStatus = null,
                        TargetServiceInternalStatus = DTO.Enums.ServiceStatus.DeactivatingError,
                        IsTerminatingUpdate = true,
                        WorkOrderType = ReadModel.Enums.FiberServiceWorkOrderType.Deactivation,
                        NotifyOperator = true,
                        NotifyCustomer = false
                    };

                case DTO.OFGenericStatusUpdateNoticeStatus.Modified:
                    return new StatusUpdateInfo
                    {
                        EventType = DTO.Enums.FiberServiceEventType.LineModified,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.ModificationCompleted,
                        TargetServiceConnectivityStatus = null,
                        TargetServiceInternalStatus = null,
                        IsTerminatingUpdate = true,
                        WorkOrderType = workOrder.Type == ReadModel.Enums.FiberServiceWorkOrderType.MigrationKit
                                                    ? ReadModel.Enums.FiberServiceWorkOrderType.MigrationKit
                                                    : ReadModel.Enums.FiberServiceWorkOrderType.Modification,
                        NotifyOperator = false,
                        NotifyCustomer = false
                    };

                case DTO.OFGenericStatusUpdateNoticeStatus.ModificationKO:
                    return new StatusUpdateInfo
                    {
                        EventType = DTO.Enums.FiberServiceEventType.LineModificationFailed,
                        TargetWorkOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.ModificationFailed,
                        TargetServiceConnectivityStatus = null,
                        TargetServiceInternalStatus = null,
                        IsTerminatingUpdate = true,
                        WorkOrderType = workOrder.Type == ReadModel.Enums.FiberServiceWorkOrderType.MigrationKit
                                                    ? ReadModel.Enums.FiberServiceWorkOrderType.MigrationKit
                                                    : ReadModel.Enums.FiberServiceWorkOrderType.Modification,
                        NotifyOperator = true,
                        NotifyCustomer = false
                    };

                default:
                    throw new OpenFiberNoticeProcessingException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTVALID.AddPar("NewStatus (STATO_ORDINE)"),
                        ofReasonCode: ReadModel.OFNoticeProcessingResultReasonCode.InvalidValueValidationError,
                        ofReasonMessage: MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTVALID.AddPar("STATO_ORDINE").Message
                    );
            }
        }

        private DTO.Enums.FiberServiceEventType GetEventType() => GetStatusUpdateInfo().EventType;

        private void SendNotifications(ActivationAppointmentInfo newActivationAppointment)
        {
            if (statusUpdateInfo.NotifyOperator)
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyOFDeliveryProblemToOperator", new DTO.OFDeliveryProblemOperatorNotification
                {
                    ServiceId = serviceId,
                    EventType = eventType,
                    IsMigrationEvent = Parameter.IsMigrationNotice,
                    Note = Parameter.Note,
                    NotificationDate = Parameter.NotificationDate.ToLocal(),
                    OrderCodeOLO = Parameter.OrderCodeOLO,
                    PinCode = Parameter.PinCode,
                    ReasonCode = Parameter.StatusReasonCode,
                    ReasonMessage = Parameter.StatusReasonMessage
                });
            }

            if (statusUpdateInfo.NotifyCustomer)
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberGenericEventToCustomer", new DTO.FiberGenericEventCustomerNotification
                {
                    EventType = eventType,
                    EventId = Guid.NewGuid().ToString(),
                    ServiceId = serviceId,
                    OrderId = workOrder.OrderId,
                    ReasonCode = Parameter.StatusReasonCode,
                    ActivationAppointmentDate = serviceData.ActivationAppointmentDate
                });
            }

            if (Parameter.IsMigrationNotice && serviceData.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.Migration
                && newActivationAppointment != null && newActivationAppointment.Status == DTO.Enums.FiberServiceActivationAppointmentStatus.MigrationConfirmed)
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberVoiceServiceEventToOperator", new DTO.FiberVoiceServiceEventOperatorNotification
                {
                    ServiceId = serviceId,
                    EventType = DTO.Enums.FiberServiceEventType.ActivationAccepted,
                    EventDate = newActivationAppointment.Date
                });
            }
        }

        class StatusUpdateInfo
        {
            public DTO.Enums.FiberServiceEventType EventType { get; set; }
            public DTO.Enums.FiberServiceWorkOrderStatus TargetWorkOrderStatus { get; set; }
            public DTO.Enums.ConnectivityServiceStatus? TargetServiceConnectivityStatus { get; set; }
            public DTO.Enums.ServiceStatus? TargetServiceInternalStatus { get; set; }
            public bool IsTerminatingUpdate { get; set; }
            public ReadModel.Enums.FiberServiceWorkOrderType WorkOrderType { get; set; }
            public bool NotifyOperator { get; set; }
            public bool NotifyCustomer { get; set; }
        }

        class ActivationAppointmentInfo
        {
            public DateTime Date { get; set; }
            public DTO.Enums.FiberServiceActivationAppointmentStatus Status { get; set; }
        }
    }
}