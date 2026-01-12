using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Activation.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPPrepareFWManualActivationStartNoticeProcessing : OperationBase<DTO.FWManualActivationStartNotice, ReadModel.FWManualActivationStartNoticeProcessingData, NullWorkflowOperationValidator<DTO.FWManualActivationStartNotice>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPPrepareFWManualActivationStartNoticeProcessing(DTO.FWManualActivationStartNotice parameter) : base(parameter) { }

        private static readonly ReadModel.Enums.FiberServiceWorkOrderStatus[] AllowedWorkOrderStatuses = {
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationNotStarted,
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptFailed,
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCancelled,
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCompleteFailed,
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationStarted
        };

        private static readonly ReadModel.Enums.FiberServiceEventType[] RadiusAcsActivationEventTypes = {
            ReadModel.Enums.FiberServiceEventType.RadiusUserCreated,
            ReadModel.Enums.FiberServiceEventType.RadiusUserCreateFailed,
            ReadModel.Enums.FiberServiceEventType.RadiusUserDeleted,
            ReadModel.Enums.FiberServiceEventType.RadiusUserDeleteFailed,
            ReadModel.Enums.FiberServiceEventType.AcsConfigurationCreated,
            ReadModel.Enums.FiberServiceEventType.AcsConfigurationCreateFailed,
            ReadModel.Enums.FiberServiceEventType.AcsConfigurationDeleted,
            ReadModel.Enums.FiberServiceEventType.AcsConfigurationDeleteFailed
        };

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private ServiceProvisioningLock provisioningLock;
        private ActivationOperationHelper activationOperationHelper;
        private ServiceOperationHelper serviceOperationHelper;

        private DateTime processingDateUtc;
        private int serviceId;
        private ReadModel.FiberService service;
        private ReadModel.FiberServiceWorkOrder workOrder;

        private int? serviceOperationId;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);
            activationOperationHelper = new ActivationOperationHelper(deliveryReadModelInterface);
            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;
            serviceId = Parameter.ServiceId;

            try
            {
                provisioningLock.Set(serviceId);

                SetProvisioningContext();

                PerformProvisioning();

                Result = new ReadModel.FWManualActivationStartNoticeProcessingData
                {
                    OrderId = workOrder.OrderId.Value
                };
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
            finally
            {
                provisioningLock.Release();
            }
        }

        private void SetProvisioningContext()
        {
            workOrder = activationOperationHelper.GetCurrentWorkOrder(serviceId, AllowedWorkOrderStatuses, false);
            service = deliveryReadModelInterface.GetFiberService(serviceId);

            if (service.Provider != ReadModel.Enums.FiberServiceProvider.Fastweb)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVIDERNOTSUPPORTED.AddPar(ReadModel.Enums.FiberServiceProvider.Fastweb));
            }

            if (workOrder.IsRadiusProcessed != null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_RADIUSPENDING);
            }

            if (workOrder.IsAcsProcessed != null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_ACSPENDING);
            }

            if (workOrder.IsClosed && !workOrder.IsFinalized)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_FINALIZATIONPENDING);
            }

            List<ReadModel.FiberServiceWorkOrder> otherWorkOrders = deliveryReadModelInterface.GetFiberServiceWorkOrders(
                workOrderType: DTO.Enums.FiberServiceWorkOrderType.Activation,
                orderCodeOLO: Parameter.OrderCode
            ).WorkOrders;

            if (otherWorkOrders.Any(otherWorkOrder => otherWorkOrder.WorkOrderId != workOrder.WorkOrderId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALUENOTUNIQUE.AddPar("OrderCode (Numero Ordine)"));
            }
        }

        private void PerformProvisioning()
        {
            string oldRadiusAcsOperationsMarker = Guid.NewGuid().ToString();
            List<ReadModel.FiberServiceOperation> oldRadiusAcsOperations = deliveryReadModelInterface.GetFiberServiceOperations(workOrderId: workOrder.WorkOrderId)
                .Operations.Where(op => RadiusAcsActivationEventTypes.Contains(op.EventType) && string.IsNullOrWhiteSpace(op.RequestNotificationId)).ToList();

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrder.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.ActivationStarted, processingDateUtc);

                deliveryModelInterface.SetFiberServiceConnectivityStatus(serviceId, DTO.Enums.ConnectivityServiceStatus.Activating);
                deliveryModelInterface.SetFiberServiceInternalStatus(serviceId, DTO.Enums.ServiceStatus.Activating, processingDateUtc);

                deliveryModelInterface.SetFiberServiceActivationRequested(serviceId, Parameter.ActivationRequestDate.Date);

                deliveryModelInterface.SetFiberServiceWorkOrderOloCode(workOrder.WorkOrderId, Parameter.OrderCode.ToUpperInvariant());

                deliveryModelInterface.SetFiberServiceActivationAppointmentDate(serviceId, service.ActivationAppointmentDate, ActivationAppointmentDateUtility.GetInitialStatus(service.ActivationType.IsMigration()));
                deliveryModelInterface.SetFiberServiceOFServiceId(serviceId, null);
                deliveryModelInterface.SetFiberServiceWorkOrderOFServiceId(workOrder.WorkOrderId, null);
                deliveryModelInterface.SetFiberServiceWorkOrderFinalized(workOrder.WorkOrderId, false);

                foreach (ReadModel.FiberServiceOperation oldOperation in oldRadiusAcsOperations)
                {
                    deliveryModelInterface.SetFiberServiceOperationRequestNotificationId(oldOperation.OperationId, oldRadiusAcsOperationsMarker);
                }

                serviceOperationId = serviceOperationHelper.StoreOperation(null, workOrder.WorkOrderId, DTO.Enums.FiberServiceEventType.ActivationRequestSent, GetCurrentOperation(true));

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                serviceOperationId = null;

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }
        }

        private void StoreError(Exception error, MessageCode errorCode = null)
        {
            if (workOrder == null) return;
            if (errorCode == null) errorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONFAILURE;

            try
            {
                serviceOperationHelper.StoreOperation(serviceOperationId, workOrder.WorkOrderId, DTO.Enums.FiberServiceEventType.ActivationRequestSent, GetCurrentOperation(false, ProcessingErrorUtility.GetDescription(errorCode, error)));
            }
            catch
            {
                // we can't do anything in this case...
            }
        }

        private DTO.FiberServiceOperation GetCurrentOperation(bool isSuccess, string details = null)
        {
            return new DTO.FiberServiceOperation
            {
                RequestDateUtc = processingDateUtc,
                ProcessingSessionId = ParentWorkflow.Message.SessionID,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingAttempt = 1,
                ProcessingManualExecution = true,
                ProcessingSuccess = isSuccess,
                ProcessingDetails = details
            };
        }

        public override void Reverse()
        {
            provisioningLock?.Release();
        }
    }
}