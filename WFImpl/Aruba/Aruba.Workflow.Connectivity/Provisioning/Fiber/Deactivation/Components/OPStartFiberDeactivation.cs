using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using OpenFiberDeactivationOrderService = Aruba.ServiceReferences.OpenFiberDeactivationOrderService;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPStartFiberDeactivation : OperationBase<DTO.StartFiberDeactivationRequest, ReadModel.FiberProvisioningOperationResult, NullWorkflowOperationValidator<DTO.StartFiberDeactivationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPStartFiberDeactivation(DTO.StartFiberDeactivationRequest parameter) : base(parameter) { }

        private static readonly string OperationServiceNote = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Deactivation.Start.NoteContent") ?? "WFStartFiberDeactivation";

        private readonly ServiceManager serviceManager = new ServiceManager();
        private readonly SoapPayloadSerializer operationPayloadSerializer = SoapPayloadSerializer.ForOperation(typeof(OpenFiberDeactivationOrderService.OLO_DeactivationOrder), "OLO_DeactivationOrder");

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_SERV_ReadModelInterface servReadModelInterface;
        private ServiceOperationHelper serviceOperationHelper;
        private ServiceProvisioningLock provisioningLock;

        private DateTime processingDateUtc;
        private bool isAutomaticExecution;
        private int serviceId;
        private DTO.Enums.FiberServiceDeactivationReason? deactivationReason;
        private ReadModel.FiberService service;
        private List<ReadModel.FiberServiceAdditionalService> additionalServices;
        private List<ReadModel.FiberServiceAdditionalService> additionalServicesToDeactivate;
        private readonly List<ReadModel.FiberServiceAdditionalService> yoloServicesToDeactivate = new List<ReadModel.FiberServiceAdditionalService>();

        private int? workOrderId;
        private string workOrderCodeOLO;
        private ProvisioningOperation provisioningOperation;
        private int? serviceOperationId;
        private bool requestLineDeprovisioning;
        private bool isMigratedOut;

        private bool isProvisioningInitialized = false;
        private bool isRadiusPending = true;
        private bool isAcsPending = true;

        private bool isVoiceDeactivationPending = false;
        private bool isRouterReturnPending = false;

        private bool changeInternalStatusOnError = false;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            servReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;
            isAutomaticExecution = !Parameter.ForceDeactivation;
            serviceId = Parameter.ServiceId;

            try
            {
                provisioningLock.Set(serviceId);
                SetProvisioningContext();

                SetProvisioningInitialState();

                if (requestLineDeprovisioning)
                {
                    provisioningOperation = SendProvisioningRequest(CreateProvisioningRequest());
                }
                Result = provisioningOperation?.ToResult() ?? new ReadModel.FiberProvisioningOperationResult { IsProvisioningSuccess = true };

                ProcessProvisioningResult();

                provisioningOperation?.EnsureSuccess();
                provisioningLock.Release();
            }
            catch (WorkflowOperationException ex)
            {
                StoreError(ex.SystemException, ex.MessageCode);
                throw;
            }
            catch (Exception ex)
            {
                StoreError(ex);
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONFAILURE, ex);
            }
        }

        private void SetProvisioningContext()
        {
            service = deliveryReadModelInterface.GetFiberService(serviceId);
            additionalServices = deliveryReadModelInterface.GetFiberServiceAdditionalServices(serviceId);
            additionalServicesToDeactivate = additionalServices.Where(additionalService => additionalService.IsExtraBandwidth).ToList();

            ReadModel.FiberServiceAdditionalService voiceService = additionalServices.SingleOrDefault(srv => srv.AdditionalServiceId == service.VoiceAdditionalServiceId);
            isVoiceDeactivationPending = voiceService != null
                && voiceService.ServiceStatus != ReadModel.Enums.ServiceStatuses.NotActive
                && voiceService.ServiceStatus != ReadModel.Enums.ServiceStatuses.ActivationNotStarted
                && !voiceService.DeactivationScheduledOnUtc.HasValue
                && !voiceService.DeactivatedOnUtc.HasValue;

            isMigratedOut = service.MigratedOutOnUtc.HasValue;
            requestLineDeprovisioning = service.ConnectionType == ReadModel.Enums.FiberServiceConnectionType.OpenFiberFtth && !isMigratedOut;

            deactivationReason = Parameter.Reason;
            if (!deactivationReason.HasValue && isAutomaticExecution)
            {
                if (service.AutoDeactivationRequested)
                {
                    deactivationReason = DTO.Enums.FiberServiceDeactivationReason.Unpaid;
                }
                else if (isMigratedOut)
                {
                    deactivationReason = DTO.Enums.FiberServiceDeactivationReason.Migration;
                }
            }

            changeInternalStatusOnError = false;

            if (isAutomaticExecution && !service.AutoDeactivationRequested && !service.IsDeactivationPending)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERDEACTIVATION_DEACTIVATIONNOTPENDING);
            }

            if (isAutomaticExecution && service.AutoDeactivationRequested && !service.IsAutoDeactivationEnabled && !service.IsDeactivationPending)
            {
                SetPendingRequestProcessed();
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERDEACTIVATION_AUTODEACTIVATIONDISABLED);
            }

            if (service.InternalStatus == ReadModel.Enums.ServiceStatuses.Deactivated)
            {
                SetPendingRequestProcessed();
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERDEACTIVATION_SERVICEALREADYDEACTIVATED);
            }

            if (!service.ActivatedOnUtc.HasValue)
            {
                SetPendingRequestProcessed();
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERDEACTIVATION_SERVICENOTACTIVE);
            }

            ReadModel.FiberServiceWorkOrder existingWorkOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(serviceId, DTO.Enums.FiberServiceWorkOrderType.Deactivation);
            if (existingWorkOrder != null)
            {
                if (existingWorkOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.DeactivationCompleted)
                {
                    SetPendingRequestProcessed();
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERDEACTIVATION_DEACTIVATIONALREADYSTARTED);
                }

                if (!existingWorkOrder.IsClosed)
                {
                    workOrderId = existingWorkOrder.WorkOrderId;
                    workOrderCodeOLO = existingWorkOrder.OrderCodeOLO;
                    isRadiusPending = !existingWorkOrder.IsRadiusProcessed.HasValue;
                    isAcsPending = !existingWorkOrder.IsAcsProcessed.HasValue;
                    isProvisioningInitialized = existingWorkOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.DeactivationStarted;
                }
            }

            changeInternalStatusOnError = true;

            if (!workOrderId.HasValue)
            {
                workOrderCodeOLO = GenerateOLOCode();
                workOrderId = CreateWorkOrder();
            }

            if (service.RouterTypeCode != null)
            {
                ReadModel.FiberServiceWorkOrder routerReturnWorkOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(serviceId, DTO.Enums.FiberServiceWorkOrderType.RouterReturn);
                isRouterReturnPending = routerReturnWorkOrder == null;
            }

            ReadModel.FiberServiceAdditionalService yoloCyberSecurityToDeactivate = additionalServices.SingleOrDefault(service => service.AdditionalServiceType == ReadModel.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus && !service.DeactivationScheduledOnUtc.HasValue && !service.DeactivatedOnUtc.HasValue);
            ReadModel.FiberServiceAdditionalService yoloHomeAssistanceToDeactivate = additionalServices.SingleOrDefault(service => service.AdditionalServiceType == ReadModel.Enums.FiberServiceAdditionalServiceType.YoloHomeAssistance && !service.DeactivationScheduledOnUtc.HasValue && !service.DeactivatedOnUtc.HasValue);

            if (yoloCyberSecurityToDeactivate != null)
            {
                ReadModel.FiberYoloCyberSecurityService yoloService = deliveryReadModelInterface.GetFiberYoloCyberSecurityService(additionalServiceId: yoloCyberSecurityToDeactivate.AdditionalServiceId);
                if (yoloService.ActivationDate <= DateTime.Today)
                {
                    yoloServicesToDeactivate.Add(yoloCyberSecurityToDeactivate);
                }
            }

            if (yoloHomeAssistanceToDeactivate != null)
            {
                ReadModel.FiberYoloHomeAssistanceService yoloService = deliveryReadModelInterface.GetFiberYoloHomeAssistanceService(additionalServiceId: yoloHomeAssistanceToDeactivate.AdditionalServiceId);
                if (yoloService.ActivationDate <= DateTime.Today)
                {
                    yoloServicesToDeactivate.Add(yoloHomeAssistanceToDeactivate);
                }
            }
        }

        private void SetProvisioningInitialState()
        {
            ReadModel.FiberAutoRenewInfo autoRenewInfo = null;
            int? suspensionWorkOrderId = null;

            if (!isProvisioningInitialized)
            {
                ReadModel.FiberServiceWorkOrder suspensionWorkOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(serviceId, DTO.Enums.FiberServiceWorkOrderType.Suspension);
                if (suspensionWorkOrder != null && !suspensionWorkOrder.IsClosed)
                {
                    suspensionWorkOrderId = suspensionWorkOrder.WorkOrderId;
                }

                autoRenewInfo = servReadModelInterface.GetFiberInfoAutoRenew(serviceId);
            }

            try
            {
                deliveryModelInterface.BeginTransaction();

                if (!isProvisioningInitialized)
                {
                    DateTime deactivationRequestedOnUtc = service.DeactivationRequestedOnUtc ?? DateTime.Today;

                    deliveryModelInterface.SetFiberServiceDeactivated(serviceId, DTO.Enums.ServiceStatus.Deactivating, deactivationRequestedOnUtc, null, processingDateUtc);
                    deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId.Value, DTO.Enums.FiberServiceWorkOrderStatus.DeactivationStarted, processingDateUtc);

                    if (isVoiceDeactivationPending)
                    {
                        RequestVoiceDeactivation(deactivationRequestedOnUtc);
                    }

                    if (isRouterReturnPending)
                    {
                        RequestRouterReturn();
                    }

                    if (yoloServicesToDeactivate.Count > 0)
                    {
                        RequestYoloServicesDeactivation();
                    }

                    foreach (ReadModel.FiberServiceAdditionalService additionalService in additionalServicesToDeactivate)
                    {
                        deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(additionalService.AdditionalServiceId, DTO.Enums.ServiceStatus.Deactivating, null);
                    }

                    if (suspensionWorkOrderId.HasValue)
                    {
                        deliveryModelInterface.UpdateFiberServiceWorkOrder(suspensionWorkOrderId.Value, DTO.Enums.FiberServiceWorkOrderStatus.DeactivationStarted, processingDateUtc, processingDateUtc);
                    }

                    deliveryModelInterface.SetFiberServiceAutoSuspensionRequest(serviceId, false);
                    deliveryModelInterface.SetFiberServiceAutoRenewFrequency(serviceId, null);
                    deliveryModelInterface.SetCustomerDocumentForServiceActive(serviceId, DTO.Enums.ServiceType.Fiber, false);

                    if (!isAutomaticExecution)
                    {
                        deliveryModelInterface.SetFiberServicePendingDeactivation(serviceId, true); // set this flag to allow automatic retry in case of failure

                        try
                        {
                            deliveryModelInterface.InsertServiceNote(serviceId, OperationServiceNote, Parameter.Operator);
                        }
                        catch
                        {
                            // it's not a very important operation so do nothing
                        }
                    }
                }

                if (deactivationReason.HasValue)
                {
                    deliveryModelInterface.SetFiberServiceDeactivationReason(serviceId, deactivationReason.Value);
                }

                if (isRadiusPending || isAcsPending)
                {
                    deliveryModelInterface.SetFiberServiceWorkOrderOFServiceId(workOrderId.Value, service.OFServiceId);
                }

                if (isRadiusPending)
                {
                    deliveryModelInterface.SetFiberServiceWorkOrderRadiusProcessed(workOrderId.Value, false);
                }

                if (isAcsPending)
                {
                    deliveryModelInterface.SetFiberServiceWorkOrderAcsProcessed(workOrderId.Value, false);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }

            if (!isProvisioningInitialized)
            {
                if (autoRenewInfo?.Enabled == true)
                {
                    DisableAutoPay();
                }

                if (isAutomaticExecution)
                {
                    if (!isMigratedOut)
                    {
                        NotifyBilling();
                    }

                    NotifyOperator();
                    NotifyCustomer();
                }
            }
        }

        private void ProcessProvisioningResult()
        {
            if (provisioningOperation?.HasReachedProvider == true)
            {
                // after request has reached OF, no matter if it was successful or not, we don't want to process it anymore
                SetPendingRequestProcessed();
            }

            if (provisioningOperation != null)
            {
                StoreOperation(false);
            }

            SaveProvisioningResult();
            changeInternalStatusOnError = false;

            StoreOperation(true);
        }

        private void SaveProvisioningResult()
        {
            DTO.Enums.ServiceStatus internalServiceStatus = Result.IsProvisioningSuccess ? DTO.Enums.ServiceStatus.Deactivating : DTO.Enums.ServiceStatus.DeactivatingError;

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceInternalStatus(serviceId, internalServiceStatus, processingDateUtc);

                if (Result.IsProvisioningSuccess)
                {
                    // OpenFiber says it's safe to assume that fiber is deactivated right after the deactivation request was successfully sent to them
                    // Fastweb deactivation is a manual process so we also assume that fiber is deactivated at this point (even if operator didn't request deactivation in Fastweb panel yet)

                    deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId.Value, DTO.Enums.FiberServiceWorkOrderStatus.DeactivationCompleted, processingDateUtc, processingDateUtc);

                    foreach (ReadModel.FiberServiceAdditionalService additionalService in additionalServicesToDeactivate)
                    {
                        deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(additionalService.AdditionalServiceId, DTO.Enums.ServiceStatus.Deactivated, DateTime.Today);
                    }

                    deliveryModelInterface.SetFiberServiceAutoDeactivationRequest(serviceId, false);
                    deliveryModelInterface.SetFiberServicePendingDeactivation(serviceId, false);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }
        }

        private ProvisioningOperation SendProvisioningRequest(OpenFiberDeactivationOrderService.OLO_DeactivationOrder_Req request)
        {
            OpenFiberDeactivationOrderService.Response response;

            OpenFiberDeactivationOrderService.OLO_DeactivationOrderClient deactivationOrderService = serviceManager.GetOpenFiberDeactivationOrderService();

            try
            {
                response = deactivationOrderService.OLO_DeactivationOrder(request);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPENFIBERREQUESTFAILURE, ex);
            }

            return new ProvisioningOperation
            {
                Request = request,
                Response = response
            };
        }

        private OpenFiberDeactivationOrderService.OLO_DeactivationOrder_Req CreateProvisioningRequest() => new OpenFiberDeactivationOrderService.OLO_DeactivationOrder_Req
        {
            CODICE_OPERATORE = OpenFiberProvisioningConstants.OperatorCode,
            CODICE_ORDINE_OLO = workOrderCodeOLO,
            DATA_NOTIFICA = processingDateUtc.ToLocalTime(),
            ID_NOTIFICA = GetNextNotificationId(),
            ID_RISORSA = service.OFResourceId
        };

        private int CreateWorkOrder()
        {
            return deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                OrderCodeOLO = workOrderCodeOLO,
                Type = DTO.Enums.FiberServiceWorkOrderType.Deactivation,
                FiberServiceId = serviceId,
                StartDateUtc = processingDateUtc,
                Status = DTO.Enums.FiberServiceWorkOrderStatus.DeactivationNotStarted
            });
        }

        private void StoreOperation(bool isProcessingFinished)
        {
            try
            {
                DTO.Enums.FiberServiceEventType operationEventType = GetOperationEventType();
                DTO.FiberServiceOperation currentOperation = GetCurrentOperation(isProcessingFinished);

                serviceOperationId = StoreOperation(operationEventType, currentOperation);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONSTOREFAILURE, ex);
            }
        }

        private int StoreOperation(DTO.Enums.FiberServiceEventType operationEventType, DTO.FiberServiceOperation currentOperation)
        {
            ReadModel.FiberServiceOperation previousOperation = null;
            if (operationEventType == DTO.Enums.FiberServiceEventType.LineDeactivationRequestFailed && isAutomaticExecution)
            {
                previousOperation = GetPreviousOperation();

                if (previousOperation != null && (int)previousOperation.EventType == (int)operationEventType)
                {
                    currentOperation.ProcessingAttempt = previousOperation.ProcessingAttempt;
                }
            }

            return serviceOperationHelper.StoreOperation(serviceOperationId, workOrderId.Value, operationEventType, currentOperation, previousOperation);
        }

        private void StoreError(Exception error, MessageCode errorCode = null)
        {
            if (changeInternalStatusOnError)
            {
                try
                {
                    deliveryModelInterface.SetFiberServiceInternalStatus(serviceId, DTO.Enums.ServiceStatus.DeactivatingError, processingDateUtc);
                }
                catch
                {
                    // just leave internal status as-is
                }
            }

            if (!workOrderId.HasValue) return;
            if (errorCode == null) errorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONFAILURE;

            try
            {
                DTO.Enums.FiberServiceEventType operationEventType = GetOperationEventType(true);
                DTO.FiberServiceOperation currentOperation = GetCurrentOperation(false, ProcessingErrorUtility.GetDescription(errorCode, error));

                StoreOperation(operationEventType, currentOperation);
            }
            catch
            {
                // we can't do anything in this case...
            }
        }

        private DTO.Enums.FiberServiceEventType GetOperationEventType(bool isError = false) => provisioningOperation?.HasReachedProvider == true || !requestLineDeprovisioning && !isError
            ? DTO.Enums.FiberServiceEventType.LineDeactivationRequestSent
            : DTO.Enums.FiberServiceEventType.LineDeactivationRequestFailed;

        private DTO.FiberServiceOperation GetCurrentOperation(bool isSuccess, string details = null) => new DTO.FiberServiceOperation
        {
            RequestDateUtc = processingDateUtc,
            RequestNotificationId = provisioningOperation?.Request?.ID_NOTIFICA,
            RequestNotificationDateUtc = processingDateUtc,
            RequestSuccess = provisioningOperation?.HasReachedProvider == true,
            RequestPayload = operationPayloadSerializer.SerializeRequestToXml(provisioningOperation?.WrappedRequest),
            RequestContent = operationPayloadSerializer.SerializePayloadToJson(provisioningOperation?.Request),
            ResponseSuccess = Result?.IsProvisioningSuccess ?? false,
            ResponseReasonCode = Result?.ProvisioningResultCode,
            ResponseReasonMessage = Result?.ProvisioningResultMessage,
            ResponsePayload = operationPayloadSerializer.SerializeResponseToXml(provisioningOperation?.WrappedResponse),
            ResponseContent = operationPayloadSerializer.SerializePayloadToJson(provisioningOperation?.Response),
            ProcessingSessionId = ParentWorkflow.Message.SessionID,
            ProcessingMessageId = ParentWorkflow.Message.MessageId,
            ProcessingManualExecution = !isAutomaticExecution,
            ProcessingAttempt = 1,
            ProcessingSuccess = isSuccess,
            ProcessingDetails = details
        };

        private ReadModel.FiberServiceOperation GetPreviousOperation() => deliveryReadModelInterface.GetFiberServiceOperations(null, workOrderId.Value, null, null, "RequestDateUtc", "DESC")
            .Operations
            .FirstOrDefault(op => op.EventType == ReadModel.Enums.FiberServiceEventType.LineDeactivationRequestSent || op.EventType == ReadModel.Enums.FiberServiceEventType.LineDeactivationRequestFailed);

        private string GenerateOLOCode()
        {
            int deactivationNumber = deliveryReadModelInterface.GetFiberServiceWorkOrders(serviceId, DTO.Enums.FiberServiceWorkOrderType.Deactivation, null, null).Count + 1;

            return deactivationNumber == 1
                ? $"{OpenFiberProvisioningConstants.OperatorCode}_S{serviceId}D"
                : $"{OpenFiberProvisioningConstants.OperatorCode}_S{serviceId}D{deactivationNumber}";
        }

        private string GetNextNotificationId()
        {
            int requestNumber = workOrderId.HasValue
                ? deliveryReadModelInterface.GetFiberServiceOperations(null, workOrderId.Value, DTO.Enums.FiberServiceEventType.LineDeactivationRequestSent, null).Count + 1
                : 1;

            return $"{workOrderCodeOLO}_STARTDEACTIVATION_{requestNumber}";
        }

        public override void Reverse()
        {
            provisioningLock?.Release();
        }

        private void SetPendingRequestProcessed()
        {
            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceAutoDeactivationRequest(serviceId, false);
                deliveryModelInterface.SetFiberServicePendingDeactivation(serviceId, false);

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
        }

        private void RequestVoiceDeactivation(DateTime deactivationScheduledOnUtc)
        {
            deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(service.VoiceAdditionalServiceId.Value, DTO.Enums.ServiceStatus.ToBeDeactivated, null, deactivationScheduledOnUtc);

            deliveryModelInterface.AddFiberServiceOperation(workOrderId.Value, DTO.Enums.FiberServiceEventType.VoiceDeactivationRequested, new DTO.FiberServiceOperation
            {
                RequestDateUtc = processingDateUtc,
                ProcessingSessionId = ParentWorkflow.Message.SessionID,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingAttempt = 1,
                ProcessingManualExecution = !isAutomaticExecution,
                ProcessingSuccess = true
            });
        }

        private void RequestRouterReturn()
        {
            int routerReturnWorkOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                OrderCodeOLO = $"Router_{serviceId}D",
                Type = DTO.Enums.FiberServiceWorkOrderType.RouterReturn,
                FiberServiceId = serviceId,
                StartDateUtc = processingDateUtc,
                Status = DTO.Enums.FiberServiceWorkOrderStatus.RouterReturnPending
            });

            deliveryModelInterface.AddFiberServiceOperation(routerReturnWorkOrderId, DTO.Enums.FiberServiceEventType.RouterReturnNeeded, new DTO.FiberServiceOperation
            {
                RequestDateUtc = DateTime.UtcNow,
                ProcessingSessionId = ParentWorkflow.Message.SessionID,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingAttempt = 1,
                ProcessingManualExecution = !isAutomaticExecution,
                ProcessingSuccess = true
            });

            int routerReturnId = deliveryModelInterface.CreateFiberServiceRouterReturn(serviceId, routerReturnWorkOrderId, processingDateUtc);

            deliveryModelInterface.SetFiberServiceRouterReturnId(serviceId, routerReturnId);
        }

        private void RequestYoloServicesDeactivation()
        {
            var provisioningAgent = new Yolo.YoloProvisioningAgent(deliveryModelInterface);

            var operation = new DTO.FiberServiceOperation
            {
                RequestDateUtc = processingDateUtc,
                ProcessingSessionId = ParentWorkflow.Message.SessionID,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingAttempt = 1,
                ProcessingManualExecution = !isAutomaticExecution,
                ProcessingSuccess = true
            };

            foreach (ReadModel.FiberServiceAdditionalService yoloService in yoloServicesToDeactivate)
            {
                int yoloWorkOrderId;
                switch (yoloService.AdditionalServiceType)
                {
                    case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus:
                        yoloWorkOrderId = provisioningAgent.StartCyberSecurityDeactivation(serviceId, yoloService.AdditionalServiceId, startDate: DateTime.Today, requestedOnUtc: processingDateUtc);
                        deliveryModelInterface.AddFiberServiceOperation(yoloWorkOrderId, DTO.Enums.FiberServiceEventType.YoloServiceDeactivationScheduled, operation);
                        break;

                    case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloHomeAssistance:
                        yoloWorkOrderId = provisioningAgent.StartHomeAssistanceDeactivation(serviceId, yoloService.AdditionalServiceId, startDate: DateTime.Today, requestedOnUtc: processingDateUtc);
                        deliveryModelInterface.AddFiberServiceOperation(yoloWorkOrderId, DTO.Enums.FiberServiceEventType.YoloServiceDeactivationScheduled, operation);
                        break;
                }
            }
        }

        private void DisableAutoPay()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFDisableFiberAutoPay", new DTO.DisableFiberAutoPayRequest
            {
                ServiceId = serviceId
            });
        }

        private void NotifyOperator()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberGenericEventToOperator", new DTO.FiberGenericEventOperatorNotification
            {
                EventType = DTO.Enums.FiberServiceEventType.LineDeactivationRequestSent,
                EventDate = DateTime.Now,
                ServiceId = Parameter.ServiceId
            });
        }

        private void NotifyCustomer()
        {
            if (isMigratedOut) return;

            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberGenericEventToCustomer", new DTO.FiberGenericEventCustomerNotification
            {
                EventType = DTO.Enums.FiberServiceEventType.LineDeactivated,
                EventDate = DateTime.Today,
                EventId = Guid.NewGuid().ToString(),
                ServiceId = Parameter.ServiceId
            });

            if (service.PendingRenewOrderId.HasValue)
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberOrderProcessingEventToCustomer", new DTO.FiberOrderProcessingEventCustomerNotification
                {
                    EventType = DTO.Enums.FiberServiceEventType.LineDeactivated,
                    ServiceId = Parameter.ServiceId,
                    OrderId = service.PendingRenewOrderId.Value
                });
            }
        }

        private void NotifyBilling()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberGenericEventToBilling", new DTO.FiberGenericEventBillingNotification
            {
                EventType = DTO.Enums.FiberServiceEventType.LineDeactivationRequestSent,
                EventDate = DateTime.Now,
                ServiceId = Parameter.ServiceId
            });
        }

        class ProvisioningOperation
        {
            public OpenFiberDeactivationOrderService.OLO_DeactivationOrder_Req Request { get; set; }
            public OpenFiberDeactivationOrderService.Response Response { get; set; }

            public OpenFiberDeactivationOrderService.OLO_DeactivationOrderRequest WrappedRequest => new OpenFiberDeactivationOrderService.OLO_DeactivationOrderRequest(Request);
            public OpenFiberDeactivationOrderService.OLO_DeactivationOrderResponse WrappedResponse => new OpenFiberDeactivationOrderService.OLO_DeactivationOrderResponse(Response);

            public bool IsSuccess => Response.ESITO == "0";
            public bool HasReachedProvider => Response.ESITO == "0" || !string.Equals(Response.CODICE_MOTIVAZIONE, "A04", StringComparison.InvariantCultureIgnoreCase); // any other error than "Errore Tecnico di Interfaccia" is considered as delivered message (because in such case automatic retry doesn't make sense since someone needs to analyze the error)

            public void EnsureSuccess()
            {
                if (!IsSuccess)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPENFIBERREQUESTREJECTED.AddPar(Response.CODICE_MOTIVAZIONE ?? string.Empty, Response.MOTIVAZIONE ?? string.Empty));
                }
            }

            public ReadModel.FiberProvisioningOperationResult ToResult() => new ReadModel.FiberProvisioningOperationResult
            {
                IsProvisioningSuccess = IsSuccess,
                ProvisioningResultCode = Response.CODICE_MOTIVAZIONE,
                ProvisioningResultMessage = Response.MOTIVAZIONE
            };
        }
    }
}