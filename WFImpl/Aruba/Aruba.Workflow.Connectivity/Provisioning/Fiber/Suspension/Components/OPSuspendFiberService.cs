using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Radius = Aruba.Interfaces.Connectivity.Radius;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPSuspendFiberService : OperationBase<DTO.SuspendFiberServiceRequest, ReadModel.FiberProvisioningOperationResult, NullWorkflowOperationValidator<DTO.SuspendFiberServiceRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPSuspendFiberService(DTO.SuspendFiberServiceRequest parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private ServiceOperationHelper serviceOperationHelper;
        private ServiceProvisioningLock provisioningLock;

        private Radius.ApiClient radiusApiClient = new Radius.ApiClient();

        private DateTime processingDateUtc;
        private bool isAutomaticExecution;
        private int serviceId;
        private ReadModel.FiberService service;
        private int? workOrderId;
        private string workOrderCodeOLO;
        private ProvisioningOperation provisioningOperation;
        private int? serviceOperationId;

        private bool isProvisioningInitialized = false;
        private bool changeInternalStatusOnError = false;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;
            isAutomaticExecution = Parameter.IsAutomaticOperation;
            serviceId = Parameter.ServiceId;

            try
            {
                provisioningLock.Set(serviceId);
                SetProvisioningContext();

                SetProvisioningInitialState();

                provisioningOperation = SendProvisioningRequest();
                Result = provisioningOperation.ToResult();

                ProcessProvisioningResult();

                provisioningOperation.EnsureSuccess();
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

            if (isAutomaticExecution && !service.IsAutoSuspensionEnabled)
            {
                SetPendingRequestProcessed();
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERSUSPENSION_AUTOSUSPENSIONDISABLED);
            }

            if (isAutomaticExecution && !service.AutoSuspensionRequested)
            {
                SetPendingRequestProcessed();
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERSUSPENSION_SUSPENSIONNOTPENDING);
            }

            if (isAutomaticExecution && service.SuspensionReason != ReadModel.Enums.FiberServiceSuspensionReason.RevertedSddPayment && (!service.ExpiresOnUtc.HasValue || service.ExpiresOnUtc.Value > DateTime.UtcNow))
            {
                SetPendingRequestProcessed();
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERSUSPENSION_SUSPENSIONNOTPENDING);
            }

            if (service.InternalStatus == ReadModel.Enums.ServiceStatuses.Suspended)
            {
                SetPendingRequestProcessed(keepSuspensionReason: true);
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERSUSPENSION_SERVICEALREADYSUSPENDED);
            }

            if (!service.ActivatedOnUtc.HasValue)
            {
                SetPendingRequestProcessed();
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERSUSPENSION_SERVICENOTACTIVE);
            }

            if (service.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.Deactivated || service.AutoDeactivationRequested)
            {
                SetPendingRequestProcessed();
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERSUSPENSION_SERVICEDEACTIVATED);
            }

            ReadModel.FiberServiceWorkOrder existingWorkOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(serviceId, DTO.Enums.FiberServiceWorkOrderType.Suspension);
            if (existingWorkOrder != null && !existingWorkOrder.IsClosed)
            {
                workOrderId = existingWorkOrder.WorkOrderId;
                workOrderCodeOLO = existingWorkOrder.OrderCodeOLO;
                isProvisioningInitialized = existingWorkOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.SuspensionStarted;
            }

            changeInternalStatusOnError = isAutomaticExecution;

            if (!workOrderId.HasValue)
            {
                workOrderCodeOLO = GenerateOLOCode();
                workOrderId = CreateWorkOrder();
            }
        }

        private void SetProvisioningInitialState()
        {
            if (isProvisioningInitialized) return;

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceConnectivityStatus(serviceId, DTO.Enums.ConnectivityServiceStatus.Suspended);
                deliveryModelInterface.SetFiberServiceInternalStatus(serviceId, DTO.Enums.ServiceStatus.Suspending, processingDateUtc);
                deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId.Value, DTO.Enums.FiberServiceWorkOrderStatus.SuspensionStarted, processingDateUtc);

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }
        }

        private void ProcessProvisioningResult()
        {
            if (Result.IsProvisioningSuccess)
            {
                SaveProvisioningResult();
                changeInternalStatusOnError = false;

                if (!isAutomaticExecution)
                {
                    AddOperationServiceNote();
                }
            }
        }

        private void SaveProvisioningResult()
        {
            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId.Value, DTO.Enums.FiberServiceWorkOrderStatus.SuspensionCompleted, processingDateUtc);
                deliveryModelInterface.SetFiberServiceSuspended(serviceId, DateTime.Today, DTO.Enums.ServiceStatus.Suspended, processingDateUtc);
                deliveryModelInterface.SetFiberServiceAutoSuspensionRequest(serviceId, isRequested: false, suspensionReason: (DTO.Enums.FiberServiceSuspensionReason?)service.SuspensionReason); // maintain suspension reason as it will be needed later for automatic resuming

                serviceOperationId = serviceOperationHelper.StoreOperation(null, workOrderId.Value, DTO.Enums.FiberServiceEventType.LineSuspended, GetCurrentOperation(true));

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                serviceOperationId = null;

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }
        }

        private ProvisioningOperation SendProvisioningRequest()
        {
            Radius.ApiResult result = radiusApiClient.UpdateUserGroup(service.OFServiceId, OpenFiberProvisioningConstants.SuspendedServiceRadiusProfile);

            return new ProvisioningOperation
            {
                Result = result
            };
        }

        private int CreateWorkOrder()
        {
            return deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                OrderCodeOLO = workOrderCodeOLO,
                Type = DTO.Enums.FiberServiceWorkOrderType.Suspension,
                FiberServiceId = serviceId,
                StartDateUtc = processingDateUtc,
                Status = DTO.Enums.FiberServiceWorkOrderStatus.SuspensionNotStarted
            });
        }

        private void StoreError(Exception error, MessageCode errorCode = null)
        {
            if (changeInternalStatusOnError)
            {
                try
                {
                    deliveryModelInterface.SetFiberServiceInternalStatus(serviceId, DTO.Enums.ServiceStatus.SuspendingError, processingDateUtc);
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
                ReadModel.FiberServiceOperation previousOperation = null;
                if (isAutomaticExecution)
                {
                    previousOperation = GetPreviousOperation();
                }

                serviceOperationHelper.StoreOperation(serviceOperationId, workOrderId.Value, DTO.Enums.FiberServiceEventType.LineSuspensionFailed, GetCurrentOperation(false, ProcessingErrorUtility.GetDescription(errorCode, error)), previousOperation);
            }
            catch
            {
                // we can't do anything in this case...
            }
        }

        private DTO.FiberServiceOperation GetCurrentOperation(bool isSuccess, string details = null) => new DTO.FiberServiceOperation
        {
            RequestDateUtc = processingDateUtc,
            RequestSuccess = provisioningOperation != null,
            RequestPayload = provisioningOperation?.Result?.RequestPayload,
            RequestContent = provisioningOperation?.Result?.RequestContent,
            ResponseSuccess = Result?.IsProvisioningSuccess ?? false,
            ResponseReasonCode = Result?.ProvisioningResultCode,
            ResponseReasonMessage = Result?.ProvisioningResultMessage,
            ResponsePayload = provisioningOperation?.Result?.ResponsePayload,
            ResponseContent = provisioningOperation?.Result?.ResponseContent,
            ProcessingSessionId = ParentWorkflow.Message.SessionID,
            ProcessingMessageId = ParentWorkflow.Message.MessageId,
            ProcessingManualExecution = !isAutomaticExecution,
            ProcessingAttempt = 1,
            ProcessingSuccess = isSuccess,
            ProcessingDetails = details
        };

        private ReadModel.FiberServiceOperation GetPreviousOperation() => deliveryReadModelInterface.GetFiberServiceOperations(null, workOrderId.Value, null, null, "RequestDateUtc", "DESC")
            .Operations
            .FirstOrDefault(op => op.EventType == ReadModel.Enums.FiberServiceEventType.LineSuspended || op.EventType == ReadModel.Enums.FiberServiceEventType.LineSuspensionFailed);

        private string GenerateOLOCode()
        {
            int suspensionNumber = deliveryReadModelInterface.GetFiberServiceWorkOrders(serviceId, DTO.Enums.FiberServiceWorkOrderType.Suspension, null, null).Count + 1;

            return suspensionNumber == 1
                ? $"{OpenFiberProvisioningConstants.OperatorCode}_S{serviceId}S"
                : $"{OpenFiberProvisioningConstants.OperatorCode}_S{serviceId}S{suspensionNumber}";
        }

        private void AddOperationServiceNote()
        {
            try
            {
                deliveryModelInterface.InsertServiceNote(serviceId, Parameter.Note, Parameter.Operator);
            }
            catch
            {
                // it's not a very important operation so do nothing
            }
        }

        public override void Reverse()
        {
            provisioningLock?.Release();
        }

        private void SetPendingRequestProcessed(bool keepSuspensionReason = false)
        {
            changeInternalStatusOnError = false;

            if (service.AutoSuspensionRequested)
            {
                DTO.Enums.FiberServiceSuspensionReason? suspensionReason = keepSuspensionReason ? (DTO.Enums.FiberServiceSuspensionReason?)service.SuspensionReason : null;

                deliveryModelInterface.SetFiberServiceAutoSuspensionRequest(serviceId, isRequested: false, suspensionReason: suspensionReason);
            }
        }

        class ProvisioningOperation
        {
            public Radius.ApiResult Result { get; set; }

            public void EnsureSuccess() => Result.EnsureSuccess();

            public bool IsSuccess => Result.IsSuccess;

            public ReadModel.FiberProvisioningOperationResult ToResult() => new ReadModel.FiberProvisioningOperationResult
            {
                IsProvisioningSuccess = Result.IsSuccess,
                ProvisioningResultCode = Result != null && !Result.IsSuccess ? $"HTTP{(int)Result.ResponseStatus}" : null,
                ProvisioningResultMessage = Result != null && !Result.IsSuccess ? $"HTTP{(int)Result.ResponseStatus} - {Result.ResponseStatus}" : null
            };
        }
    }
}