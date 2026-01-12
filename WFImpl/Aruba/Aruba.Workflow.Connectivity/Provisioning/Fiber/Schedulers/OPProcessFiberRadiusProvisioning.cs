using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Radius = Aruba.Interfaces.Connectivity.Radius;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberRadiusProvisioning : OperationBase<DTO.ProcessFiberRadiusProvisioningParameter, ReadModel.ProcessFiberRadiusProvisioningResult, NullWorkflowOperationValidator<DTO.ProcessFiberRadiusProvisioningParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberRadiusProvisioning(DTO.ProcessFiberRadiusProvisioningParameter parameter) : base(parameter) { }

        private static readonly ReadModel.Enums.FiberServiceWorkOrderType[] ManualProvisioningWorkOrderTypes = {
            ReadModel.Enums.FiberServiceWorkOrderType.CgnatActivation,
            ReadModel.Enums.FiberServiceWorkOrderType.CgnatDeactivation
        };

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private FiberRadiusProvisioningHelper radiusProvisioningHelper;

        private Radius.ApiClient radiusApiClient = new Radius.ApiClient();

        private List<ReadModel.FiberServicePendingRadiusProvisioning> failedProvisionings;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            radiusProvisioningHelper = new FiberRadiusProvisioningHelper(deliveryReadModelInterface, deliveryModelInterface);

            failedProvisionings = new List<ReadModel.FiberServicePendingRadiusProvisioning>();

            var processingResults = new List<ReadModel.FiberRadiusProvisioningProcessingResult>();
            Result = new ReadModel.ProcessFiberRadiusProvisioningResult { Results = processingResults };

            try
            {
                List<ReadModel.FiberServicePendingRadiusProvisioning> pendingProvisionings = GetPendingProvisionings();
                foreach (ReadModel.FiberServicePendingRadiusProvisioning pendingProvisioning in pendingProvisionings)
                {
                    ReadModel.FiberRadiusProvisioningProcessingResult processingResult = ProcessProvisioning(pendingProvisioning);

                    processingResults.Add(processingResult);
                    if (!processingResult.IsProcessed)
                    {
                        failedProvisionings.Add(pendingProvisioning);
                    }
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_PROCESSINGFAILURE, ex);
            }

            if (processingResults.Any(result => !result.IsProcessed))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_PROCESSINGINCOMPLETE);
            }
        }

        private List<ReadModel.FiberServicePendingRadiusProvisioning> GetPendingProvisionings()
        {
            if (!Parameter.IsManualProvisioning)
            {
                return deliveryReadModelInterface.GetFiberServicePendingRadiusProvisionings();
            }

            ReadModel.FiberServiceWorkOrder workOrder = null;
            if (Parameter.WorkOrderId.HasValue)
            {
                workOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(Parameter.WorkOrderId.Value);
            }

            if (workOrder == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_PROVISIONINGTYPEUNKNOWN);
            }

            return new List<ReadModel.FiberServicePendingRadiusProvisioning>
            {
                new ReadModel.FiberServicePendingRadiusProvisioning
                {
                    WorkOrderId = workOrder.WorkOrderId,
                    WorkOrderCodeOLO = workOrder.OrderCodeOLO,
                    WorkOrderStatus = workOrder.Status,
                    WorkOrderType = workOrder.Type,
                    ServiceId = workOrder.ServiceId.Value,
                    OFServiceId = workOrder.OFServiceId
                }
            };
        }

        private ReadModel.FiberRadiusProvisioningProcessingResult ProcessProvisioning(ReadModel.FiberServicePendingRadiusProvisioning provisioningInfo)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            FiberRadiusProvisioningOperation provisioningOperation = null;
            try
            {
                FiberRadiusProvisioningType provisioningType = GetProvisioningType(provisioningInfo);
                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(provisioningInfo.ServiceId);
                ReadModel.FiberServiceIpProvisioningState ipProvisioningState = deliveryReadModelInterface.GetFiberServiceIpProvisioningState(provisioningInfo.ServiceId);

                provisioningOperation = PerformProvisioningOperation(provisioningInfo, provisioningType, service, ipProvisioningState);

                if (provisioningOperation.IsEffective != false)
                {
                    radiusProvisioningHelper.StoreOperation(provisioningOperation);
                }

                if (provisioningOperation.IsSuccess)
                {
                    SetRadiusProcessed(provisioningInfo.WorkOrderId, provisioningType, provisioningOperation.IsEffective.Value, service, ipProvisioningState);
                    NotifyCustomer(provisioningType, provisioningOperation.IsEffective.Value, service);
                }
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = ex.MessageCode;
                processingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_PROVISIONINGPROCESSINGFAILURE;
                processingException = ex;
            }

            return new ReadModel.FiberRadiusProvisioningProcessingResult
            {
                WorkOrderCodeOLO = provisioningInfo.WorkOrderCodeOLO,
                ServiceId = provisioningInfo.ServiceId,
                OrderId = provisioningInfo.OrderId,
                OFResourceId = provisioningInfo.OFResourceId,
                OFServiceId = provisioningInfo.OFServiceId,

                IsProcessed = processingErrorCode == null && provisioningOperation != null && provisioningOperation.IsSuccess,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),

                IsProvisioned = provisioningOperation?.IsSuccess ?? false,
                ProvisioningError = ProcessingErrorUtility.GetDescription(provisioningOperation?.ProvisioningErrorCode, provisioningOperation?.ProvisioningException)
            };
        }

        private FiberRadiusProvisioningOperation PerformProvisioningOperation(ReadModel.FiberServicePendingRadiusProvisioning provisioningInfo, FiberRadiusProvisioningType provisioningType, ReadModel.FiberService service, ReadModel.FiberServiceIpProvisioningState ipProvisioningState)
        {
            DateTime processingDateUtc = DateTime.UtcNow;

            MessageCode provisioningErrorCode = null;
            Exception provisioningException = null;

            bool? isEffective = null;
            Radius.ApiResult result = null;
            try
            {
                EnsureProvisioningAllowed(provisioningInfo);

                int? radiusUserId = service.RadiusUserId;
                switch (provisioningType)
                {
                    case FiberRadiusProvisioningType.CreateUser:
                        List<ReadModel.FiberServiceOperation> previousOperations = deliveryReadModelInterface.GetFiberServiceOperations(workOrderId: provisioningInfo.WorkOrderId)
                            .Operations.Where(op => string.IsNullOrWhiteSpace(op.RequestNotificationId)).ToList();

                        isEffective = !previousOperations.Any(previousOperation => previousOperation.EventType == ReadModel.Enums.FiberServiceEventType.RadiusUserCreated);
                        if (isEffective.Value)
                        {
                            if (!radiusUserId.HasValue)
                            {
                                radiusUserId = AssignRadiusUserId(service.ServiceID);
                            }

                            Func<ReadModel.Enums.ServiceStatuses, bool> canActivateStaticIp = status => status == ReadModel.Enums.ServiceStatuses.ToBeActivated
                                || status == ReadModel.Enums.ServiceStatuses.Active; // for reactivation when deactivated by mistake

                            DTO.Enums.FiberServiceIpAddressType? ipv4AddressType = null;

                            if (canActivateStaticIp(ipProvisioningState.StaticIpv4ServiceStatus))
                            {
                                ipv4AddressType = DTO.Enums.FiberServiceIpAddressType.Ipv4;
                            }
                            else if (ipProvisioningState.IsCgnatEnabled)
                            {
                                ipv4AddressType = DTO.Enums.FiberServiceIpAddressType.Cgnat;
                            }

                            string ipv4Address = ipv4AddressType.HasValue
                                ? AssignIpAddress(ipv4AddressType.Value, service)
                                : null;

                            string ipv6Address = canActivateStaticIp(ipProvisioningState.StaticIpv6ServiceStatus)
                                ? AssignIpAddress(DTO.Enums.FiberServiceIpAddressType.Ipv6, service)
                                : null;

                            result = radiusApiClient.CreateUser(provisioningInfo.OFServiceId, radiusUserId.Value, service.RadiusProfile, ipv6Address, ipv4Address);
                            result.EnsureSuccess();
                        }
                        break;

                    case FiberRadiusProvisioningType.DeleteUser:
                        isEffective = true;

                        result = radiusApiClient.DeleteUser(provisioningInfo.OFServiceId);
                        result.EnsureSuccess();

                        ReleaseIpAddress(service.ServiceID, false);
                        break;

                    case FiberRadiusProvisioningType.RevertCreateUser:
                        isEffective = radiusUserId.HasValue;

                        if (isEffective.Value)
                        {
                            result = radiusApiClient.DeleteUser(provisioningInfo.OFServiceId);
                            result.EnsureSuccess();

                            ReleaseIpAddress(service.ServiceID, true);
                        }
                        break;

                    case FiberRadiusProvisioningType.EnableStaticIpv4Address:
                        isEffective = service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Deactivated
                            && (service.StaticIpv4ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeActivated || service.StaticIpv4ServiceStatus == ReadModel.Enums.ServiceStatuses.Activating);

                        if (isEffective.Value)
                        {
                            if (provisioningInfo.WorkOrderStatus != ReadModel.Enums.FiberServiceWorkOrderStatus.StaticIpv4ActivationStarted)
                            {
                                SetStaticIpProcessing(provisioningInfo.WorkOrderId, service.StaticIpv4AdditionalServiceId.Value, DTO.Enums.FiberServiceWorkOrderStatus.StaticIpv4ActivationStarted);
                            }

                            string ipAddress = AssignIpAddress(DTO.Enums.FiberServiceIpAddressType.Ipv4, service);

                            result = radiusApiClient.EnableStaticIpv4Address(provisioningInfo.OFServiceId, ipAddress);
                            result.EnsureSuccess();

                            if (ipProvisioningState.IsCgnatEnabled || ipProvisioningState.CgnatPendingWorkOrderId.HasValue)
                            {
                                ReleaseIpAddress(service.ServiceID, false, DTO.Enums.FiberServiceIpAddressType.Cgnat);
                            }
                        }
                        break;

                    case FiberRadiusProvisioningType.DisableStaticIpv4Address:
                        isEffective = service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Deactivated
                            && (service.StaticIpv4ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeDeactivated || service.StaticIpv4ServiceStatus == ReadModel.Enums.ServiceStatuses.Deactivating);

                        if (isEffective.Value)
                        {
                            if (IsCgnatDefault(service))
                            {
                                string cgnatAddress = AssignIpAddress(DTO.Enums.FiberServiceIpAddressType.Cgnat, service);
                                result = radiusApiClient.EnableStaticIpv4Address(provisioningInfo.OFServiceId, cgnatAddress);
                            }
                            else
                            {
                                result = radiusApiClient.DisableStaticIpv4Address(provisioningInfo.OFServiceId);
                            }
                            result.EnsureSuccess();

                            ReleaseIpAddress(service.ServiceID, false, DTO.Enums.FiberServiceIpAddressType.Ipv4);
                        }
                        break;

                    case FiberRadiusProvisioningType.EnableStaticIpv6Address:
                        isEffective = service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Deactivated
                            && (service.StaticIpv6ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeActivated || service.StaticIpv6ServiceStatus == ReadModel.Enums.ServiceStatuses.Activating);

                        if (isEffective.Value)
                        {
                            if (provisioningInfo.WorkOrderStatus != ReadModel.Enums.FiberServiceWorkOrderStatus.StaticIpv6ActivationStarted)
                            {
                                SetStaticIpProcessing(provisioningInfo.WorkOrderId, service.StaticIpv6AdditionalServiceId.Value, DTO.Enums.FiberServiceWorkOrderStatus.StaticIpv6ActivationStarted);
                            }

                            string ipAddress = AssignIpAddress(DTO.Enums.FiberServiceIpAddressType.Ipv6, service);

                            result = radiusApiClient.EnableStaticIpv6Address(provisioningInfo.OFServiceId, ipAddress);
                            result.EnsureSuccess();
                        }
                        break;

                    case FiberRadiusProvisioningType.DisableStaticIpv6Address:
                        isEffective = service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Deactivated
                            && (service.StaticIpv6ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeDeactivated || service.StaticIpv6ServiceStatus == ReadModel.Enums.ServiceStatuses.Deactivating);

                        if (isEffective.Value)
                        {
                            result = radiusApiClient.DisableStaticIpv6Address(provisioningInfo.OFServiceId);
                            result.EnsureSuccess();

                            ReleaseIpAddress(service.ServiceID, false, DTO.Enums.FiberServiceIpAddressType.Ipv6);
                        }
                        break;

                    case FiberRadiusProvisioningType.EnableCgnat:
                        isEffective = provisioningInfo.WorkOrderId == ipProvisioningState.CgnatPendingWorkOrderId
                            && service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Deactivated && ipProvisioningState.StaticIpv4ServiceStatus == ReadModel.Enums.ServiceStatuses.NotActive;

                        if (isEffective.Value)
                        {
                            if (provisioningInfo.WorkOrderStatus != ReadModel.Enums.FiberServiceWorkOrderStatus.CgnatActivationStarted)
                            {
                                deliveryModelInterface.UpdateFiberServiceWorkOrder(provisioningInfo.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.CgnatActivationStarted, processingDateUtc);
                            }

                            string cgnatAddress = AssignIpAddress(DTO.Enums.FiberServiceIpAddressType.Cgnat, service);

                            result = radiusApiClient.EnableStaticIpv4Address(provisioningInfo.OFServiceId, cgnatAddress);
                            result.EnsureSuccess();
                        }
                        break;

                    case FiberRadiusProvisioningType.DisableCgnat:
                        isEffective = provisioningInfo.WorkOrderId == ipProvisioningState.CgnatPendingWorkOrderId
                            && service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Deactivated && ipProvisioningState.StaticIpv4ServiceStatus == ReadModel.Enums.ServiceStatuses.NotActive;

                        if (isEffective.Value)
                        {
                            if (provisioningInfo.WorkOrderStatus != ReadModel.Enums.FiberServiceWorkOrderStatus.CgnatDeactivationStarted)
                            {
                                deliveryModelInterface.UpdateFiberServiceWorkOrder(provisioningInfo.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.CgnatDeactivationStarted, processingDateUtc);
                            }

                            result = radiusApiClient.DisableStaticIpv4Address(provisioningInfo.OFServiceId);
                            result.EnsureSuccess();

                            ReleaseIpAddress(service.ServiceID, false, DTO.Enums.FiberServiceIpAddressType.Cgnat);
                        }
                        break;
                }
            }
            catch (WorkflowOperationException ex)
            {
                provisioningErrorCode = ex.MessageCode;
                provisioningException = ex.SystemException;
            }
            catch (Exception ex)
            {
                provisioningErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_PROVISIONINGOPERATIONFAILURE;
                provisioningException = ex;
            }

            return new FiberRadiusProvisioningOperation
            {
                WorkOrderId = provisioningInfo.WorkOrderId,
                IsAutomaticExecution = !Parameter.IsManualProvisioning,
                IsEffective = isEffective,
                ProvisioningDateUtc = DateTime.UtcNow,
                ProvisioningResult = result,
                ProvisioningRequest = ParentWorkflow.Message,
                ProvisioningErrorCode = provisioningErrorCode,
                ProvisioningException = provisioningException,
                SuccessEventType = GetSuccessEventType(provisioningType, service),
                FailureEventType = GetFailureEventType(provisioningType, service)
            };
        }

        private void EnsureProvisioningAllowed(ReadModel.FiberServicePendingRadiusProvisioning provisioningInfo)
        {
            if (failedProvisionings.Any(failedProvisioning => failedProvisioning.ServiceId == provisioningInfo.ServiceId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_SERVICEPROCESSINGPENDING);
            }

            ReadModel.FiberServicePendingRadiusProvisioning blockingProvisioning = failedProvisionings.FirstOrDefault(failedProvisioning => failedProvisioning.OFServiceId == provisioningInfo.OFServiceId);
            if (blockingProvisioning != null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_IDPROCESSINGPENDING.AddPar(provisioningInfo.OFServiceId, blockingProvisioning.WorkOrderCodeOLO));
            }
        }

        private void SetRadiusProcessed(int workOrderId, FiberRadiusProvisioningType provisioningType, bool isEffective, ReadModel.FiberService service, ReadModel.FiberServiceIpProvisioningState ipProvisioningState)
        {
            try
            {
                deliveryModelInterface.BeginTransaction();

                switch (provisioningType)
                {
                    case FiberRadiusProvisioningType.CreateUser:
                        deliveryModelInterface.SetFiberServiceWorkOrderRadiusProcessed(workOrderId, true);
                        break;

                    case FiberRadiusProvisioningType.DeleteUser:
                        SetStaticIpProcessed(workOrderId, provisioningType, service);
                        SetCgnatProcessed(workOrderId, provisioningType, service, ipProvisioningState);
                        deliveryModelInterface.SetFiberServiceWorkOrderRadiusProcessed(workOrderId, true);
                        break;

                    case FiberRadiusProvisioningType.RevertCreateUser:
                        deliveryModelInterface.SetFiberServiceWorkOrderRadiusProcessed(workOrderId, null);
                        break;

                    case FiberRadiusProvisioningType.EnableStaticIpv4Address:
                    case FiberRadiusProvisioningType.DisableStaticIpv4Address:
                        if (isEffective)
                        {
                            SetStaticIpProcessed(workOrderId, provisioningType, service);
                            SetCgnatProcessed(workOrderId, provisioningType, service, ipProvisioningState);
                            deliveryModelInterface.SetFiberServiceWorkOrderRadiusProcessed(workOrderId, true);
                        }
                        else
                        {
                            deliveryModelInterface.SetFiberServiceWorkOrderRadiusProcessed(workOrderId, null);
                        }
                        break;

                    case FiberRadiusProvisioningType.EnableStaticIpv6Address:
                    case FiberRadiusProvisioningType.DisableStaticIpv6Address:
                        if (isEffective)
                        {
                            SetStaticIpProcessed(workOrderId, provisioningType, service);
                            deliveryModelInterface.SetFiberServiceWorkOrderRadiusProcessed(workOrderId, true);
                        }
                        else
                        {
                            deliveryModelInterface.SetFiberServiceWorkOrderRadiusProcessed(workOrderId, null);
                        }
                        break;

                    case FiberRadiusProvisioningType.EnableCgnat:
                    case FiberRadiusProvisioningType.DisableCgnat:
                        if (isEffective)
                        {
                            SetCgnatProcessed(workOrderId, provisioningType, service, ipProvisioningState);
                            deliveryModelInterface.SetFiberServiceWorkOrderRadiusProcessed(workOrderId, true);
                        }
                        else
                        {
                            deliveryModelInterface.SetFiberServiceWorkOrderRadiusProcessed(workOrderId, null);
                        }
                        break;
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (WorkflowOperationException)
            {
                deliveryModelInterface.RollbackTransaction();

                throw;
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_PROCESSINGSTATESETFAILURE, ex);
            }
        }

        private void SetStaticIpProcessing(int workOrderId, int additionalServiceId, DTO.Enums.FiberServiceWorkOrderStatus workOrderStatus)
        {
            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(additionalServiceId, DTO.Enums.ServiceStatus.Activating, null, workOrderId);
                deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId, workOrderStatus, DateTime.UtcNow);

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_PROVISIONING_PROCESSINGSTATESETFAILURE, ex);
            }
        }

        private void SetStaticIpProcessed(int workOrderId, FiberRadiusProvisioningType provisioningType, ReadModel.FiberService service)
        {
            DateTime processingDateUtc = DateTime.UtcNow;

            try
            {
                switch (provisioningType)
                {
                    case FiberRadiusProvisioningType.DeleteUser:
                        if (service.StaticIpv4AdditionalServiceId.HasValue)
                        {
                            bool isActive = IsStaticIpActive(service.StaticIpv4ServiceStatus);
                            DTO.Enums.ServiceStatus finalStatus = isActive ? DTO.Enums.ServiceStatus.Deactivated : DTO.Enums.ServiceStatus.NotActive;

                            deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(service.StaticIpv4AdditionalServiceId.Value, finalStatus, isActive ? processingDateUtc : (DateTime?)null, null, null);
                        }
                        if (service.StaticIpv6AdditionalServiceId.HasValue)
                        {
                            bool isActive = IsStaticIpActive(service.StaticIpv6ServiceStatus);
                            DTO.Enums.ServiceStatus finalStatus = isActive ? DTO.Enums.ServiceStatus.Deactivated : DTO.Enums.ServiceStatus.NotActive;

                            deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(service.StaticIpv6AdditionalServiceId.Value, finalStatus, isActive ? processingDateUtc : (DateTime?)null, null, null);
                        }
                        break;

                    case FiberRadiusProvisioningType.EnableStaticIpv4Address:
                        ReadModel.FiberServiceAdditionalService serviceToDeliver = deliveryReadModelInterface.GetFiberServiceAdditionalServices(service.ServiceID)
                            .SingleOrDefault(srv => srv.AdditionalServiceId == service.StaticIpv4AdditionalServiceId.Value && srv.BillingAdjustmentOrderItemId.HasValue);

                        deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(service.StaticIpv4AdditionalServiceId.Value, DTO.Enums.ServiceStatus.Active, processingDateUtc, null);
                        deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId, DTO.Enums.FiberServiceWorkOrderStatus.StaticIpv4ActivationCompleted, processingDateUtc, processingDateUtc, DateTime.Today);

                        if (serviceToDeliver != null)
                        {
                            SetStaticIpOrderDelivered(serviceToDeliver, processingDateUtc);
                        }
                        break;

                    case FiberRadiusProvisioningType.DisableStaticIpv4Address:
                        ReadModel.FiberServiceAdditionalService serviceToDisable = deliveryReadModelInterface.GetFiberServiceAdditionalServices(service.ServiceID)
                            .Single(srv => srv.AdditionalServiceId == service.StaticIpv4AdditionalServiceId.Value);

                        deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(service.StaticIpv4AdditionalServiceId.Value, DTO.Enums.ServiceStatus.Deactivated, processingDateUtc, serviceToDisable.DeactivationScheduledOnUtc, null);
                        deliveryModelInterface.SetFiberServiceStaticIpv4AdditionalService(service.ServiceID, null);
                        deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId, DTO.Enums.FiberServiceWorkOrderStatus.StaticIpv4DeactivationCompleted, processingDateUtc, processingDateUtc, DateTime.Today);

                        if (IsCgnatDefault(service))
                        {
                            deliveryModelInterface.AddFiberServiceOperation(workOrderId, DTO.Enums.FiberServiceEventType.StaticIpv4Deactivated, new DTO.FiberServiceOperation
                            {
                                RequestDateUtc = DateTime.UtcNow,
                                ProcessingSessionId = ParentWorkflow.Message.SessionID,
                                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                                ProcessingAttempt = 1,
                                ProcessingManualExecution = false,
                                ProcessingSuccess = true
                            });
                        }

                        break;

                    case FiberRadiusProvisioningType.EnableStaticIpv6Address:
                        deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(service.StaticIpv6AdditionalServiceId.Value, DTO.Enums.ServiceStatus.Active, processingDateUtc, null);
                        deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId, DTO.Enums.FiberServiceWorkOrderStatus.StaticIpv6ActivationCompleted, processingDateUtc, processingDateUtc, DateTime.Today);
                        break;

                    case FiberRadiusProvisioningType.DisableStaticIpv6Address:
                        deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(service.StaticIpv6AdditionalServiceId.Value, DTO.Enums.ServiceStatus.Deactivated, processingDateUtc, null, null);
                        deliveryModelInterface.SetFiberServiceStaticIpv6AdditionalService(service.ServiceID, null);
                        deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId, DTO.Enums.FiberServiceWorkOrderStatus.StaticIpv6DeactivationCompleted, processingDateUtc, processingDateUtc, DateTime.Today);
                        break;
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_PROVISIONING_PROCESSINGSTATESETFAILURE, ex);
            }
        }

        private void SetStaticIpOrderDelivered(ReadModel.FiberServiceAdditionalService serviceWithOrderToDeliver, DateTime processingDateUtc)
        {
            DateTime deliveryDate = DateTime.Now;
            DateTime validityStartDate = processingDateUtc.ToLocalTime().Date;
            DateTime validityEndDate = serviceWithOrderToDeliver.FirstBilledOnUtc.Value.ToLocalTime().Date; // date on which static IP will start to be included in renew

            technoCommModelInterface.SetItemEvaded(serviceWithOrderToDeliver.BillingAdjustmentOrderItemId.Value, deliveryDate, validityStartDate, validityEndDate);
        }

        private void SetCgnatProcessed(int workOrderId, FiberRadiusProvisioningType provisioningType, ReadModel.FiberService service, ReadModel.FiberServiceIpProvisioningState ipProvisioningState)
        {
            DateTime processingDateUtc = DateTime.UtcNow;

            try
            {
                switch (provisioningType)
                {
                    case FiberRadiusProvisioningType.DeleteUser:
                    case FiberRadiusProvisioningType.EnableStaticIpv4Address:
                        if (ipProvisioningState.CgnatPendingWorkOrderId.HasValue)
                        {
                            deliveryModelInterface.UpdateFiberServiceWorkOrder(ipProvisioningState.CgnatPendingWorkOrderId.Value, DTO.Enums.FiberServiceWorkOrderStatus.CgnatTransitionAborted, processingDateUtc, processingDateUtc);
                            deliveryModelInterface.SetFiberServiceCgnatPendingWorkOrderId(service.ServiceID, null);
                        }

                        if (provisioningType == FiberRadiusProvisioningType.EnableStaticIpv4Address)
                        {
                            deliveryModelInterface.SetFiberServiceCgnatEnabled(service.ServiceID, false);
                        }
                        break;

                    case FiberRadiusProvisioningType.DisableStaticIpv4Address:
                        deliveryModelInterface.SetFiberServiceCgnatEnabled(service.ServiceID, isEnabled: IsCgnatDefault(service));
                        break;

                    case FiberRadiusProvisioningType.EnableCgnat:
                        deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId, DTO.Enums.FiberServiceWorkOrderStatus.CgnatActivationCompleted, processingDateUtc, processingDateUtc);
                        deliveryModelInterface.SetFiberServiceCgnatPendingWorkOrderId(service.ServiceID, null);
                        deliveryModelInterface.SetFiberServiceCgnatEnabled(service.ServiceID, true);
                        break;

                    case FiberRadiusProvisioningType.DisableCgnat:
                        deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId, DTO.Enums.FiberServiceWorkOrderStatus.CgnatDeactivationCompleted, processingDateUtc, processingDateUtc);
                        deliveryModelInterface.SetFiberServiceCgnatPendingWorkOrderId(service.ServiceID, null);
                        deliveryModelInterface.SetFiberServiceCgnatEnabled(service.ServiceID, false);
                        break;
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_PROVISIONING_PROCESSINGSTATESETFAILURE, ex);
            }
        }

        private void NotifyCustomer(FiberRadiusProvisioningType provisioningType, bool isEffective, ReadModel.FiberService service)
        {
            DTO.FiberStaticIpEventCustomerNotification notification = null;

            switch (provisioningType)
            {
                case FiberRadiusProvisioningType.DeleteUser:
                    if (IsStaticIpActive(service.StaticIpv4ServiceStatus))
                    {
                        notification = new DTO.FiberStaticIpEventCustomerNotification
                        {
                            ServiceId = service.ServiceID,
                            StaticIpAdditionalServiceId = service.StaticIpv4AdditionalServiceId.Value,
                            EventType = DTO.Enums.FiberServiceEventType.StaticIpv4Deactivated,
                            IsOnDemandRequest = false
                        };
                    }
                    break;

                case FiberRadiusProvisioningType.DisableStaticIpv4Address:
                    if (isEffective)
                    {
                        notification = new DTO.FiberStaticIpEventCustomerNotification
                        {
                            ServiceId = service.ServiceID,
                            StaticIpAdditionalServiceId = service.StaticIpv4AdditionalServiceId.Value,
                            EventType = DTO.Enums.FiberServiceEventType.StaticIpv4Deactivated,
                            IsOnDemandRequest = true
                        };
                    }
                    break;

                case FiberRadiusProvisioningType.EnableStaticIpv4Address:
                    if (isEffective)
                    {
                        notification = new DTO.FiberStaticIpEventCustomerNotification
                        {
                            ServiceId = service.ServiceID,
                            StaticIpAdditionalServiceId = service.StaticIpv4AdditionalServiceId.Value,
                            EventType = DTO.Enums.FiberServiceEventType.StaticIpv4Activated,
                            IsOnDemandRequest = true
                        };
                    }
                    break;
            }

            if (notification != null)
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberStaticIpEventToCustomer", notification);
            }
        }

        private static bool IsStaticIpActive(ReadModel.Enums.ServiceStatuses ipServiceStatus) => ipServiceStatus == ReadModel.Enums.ServiceStatuses.Active
            || ipServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeDeactivated
            || ipServiceStatus == ReadModel.Enums.ServiceStatuses.Deactivating;

        private int AssignRadiusUserId(int serviceId)
        {
            int userId;
            try
            {
                userId = deliveryReadModelInterface.GetNextSequenceValue("FiberServiceRadiusUserId");

                deliveryModelInterface.SetFiberServiceRadiusUserId(serviceId, userId);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_USERIDASSIGNMENTFAILURE, ex);
            }

            return userId;
        }

        private string AssignIpAddress(DTO.Enums.FiberServiceIpAddressType addressType, ReadModel.FiberService service)
        {
            IpAddressAssignParams assignParams = IpAddressAssignParams.Get(addressType);

            DateTime reassignIfFreedBeforeUtc = DateTime.UtcNow.Subtract(assignParams.ReusePeriod);

            string ipAddress;
            string geocode;
            try
            {
                geocode = assignParams.UseGeoCode ? GetGeoCode(service) : null;
                ipAddress = deliveryReadModelInterface.GetAndLockFiberServiceIpAddress(service.ServiceID, addressType, geocode, reassignIfFreedBeforeUtc);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_PROVISIONING_ADDRESSASSIGNMENTFAILURE.AddPar(addressType), ex);
            }

            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_PROVISIONING_ADDRESSNOTAVAILABLE.AddPar(addressType, geocode ?? "-"));
            }

            if (!assignParams.IncludeSubnet)
            {
                ipAddress = ipAddress.Split('/')[0];
            }

            return ipAddress;
        }

        private void ReleaseIpAddress(int serviceId, bool immediateRelease, DTO.Enums.FiberServiceIpAddressType? addressType = null)
        {
            DateTime? freedOnUtc = immediateRelease ? null : (DateTime?)DateTime.UtcNow;

            try
            {
                deliveryModelInterface.SetFiberServiceIpAddressFree(serviceId, addressType, freedOnUtc);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_PROVISIONING_ADDRESSRELEASEFAILURE.AddPar(addressType?.ToString() ?? "EVERY"), ex);
            }
        }

        private string GetGeoCode(ReadModel.FiberService service)
        {
            if (service.ConnectionType == ReadModel.Enums.FiberServiceConnectionType.OpenFiberFtth)
            {
                return service.ActivationBuildingId.Split('_')[0];
            }

            string provinceCode = service.Provider == ReadModel.Enums.FiberServiceProvider.Fastweb && !string.IsNullOrWhiteSpace(service.Pop)
                ? service.Pop.Split('_')[0]
                : service.ActivationProvinceCode;

            if (string.IsNullOrWhiteSpace(provinceCode))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_PROVISIONING_ADDRESSGEOCODEUNKNOWN.AddPar("null"));
            }

            ReadModel.FiberProvinceInfo provinceInfo = technoCommReadModelInterface.GetFiberProvinces(provinceCode).SingleOrDefault();
            if (string.IsNullOrWhiteSpace(provinceInfo?.RegioneCode))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_STATICIP_PROVISIONING_ADDRESSGEOCODEUNKNOWN.AddPar(provinceCode));
            }

            return provinceInfo.RegioneCode;
        }

        private FiberRadiusProvisioningType GetProvisioningType(ReadModel.FiberServicePendingRadiusProvisioning provisioningInfo)
        {
            if (Parameter.IsManualProvisioning && !ManualProvisioningWorkOrderTypes.Contains(provisioningInfo.WorkOrderType) || !Parameter.IsManualProvisioning && ManualProvisioningWorkOrderTypes.Contains(provisioningInfo.WorkOrderType))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_PROVISIONINGTYPEUNKNOWN);
            }

            switch (provisioningInfo.WorkOrderStatus)
            {
                case ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAccepted:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptSuspended:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCompleted:
                    return FiberRadiusProvisioningType.CreateUser;

                case ReadModel.Enums.FiberServiceWorkOrderStatus.DeactivationStarted:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.DeactivationCompleted:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.DeactivationFailed:
                    return FiberRadiusProvisioningType.DeleteUser;

                case ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcquireFailed:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptFailed:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCancelled:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCompleteFailed:
                    return FiberRadiusProvisioningType.RevertCreateUser;

                case ReadModel.Enums.FiberServiceWorkOrderStatus.StaticIpv4ActivationNotStarted:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.StaticIpv4ActivationStarted:
                    return FiberRadiusProvisioningType.EnableStaticIpv4Address;

                case ReadModel.Enums.FiberServiceWorkOrderStatus.StaticIpv4DeactivationNotStarted:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.StaticIpv4DeactivationStarted:
                    return FiberRadiusProvisioningType.DisableStaticIpv4Address;

                case ReadModel.Enums.FiberServiceWorkOrderStatus.StaticIpv6ActivationNotStarted:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.StaticIpv6ActivationStarted:
                    return FiberRadiusProvisioningType.EnableStaticIpv6Address;

                case ReadModel.Enums.FiberServiceWorkOrderStatus.StaticIpv6DeactivationNotStarted:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.StaticIpv6DeactivationStarted:
                    return FiberRadiusProvisioningType.DisableStaticIpv6Address;

                case ReadModel.Enums.FiberServiceWorkOrderStatus.CgnatActivationNotStarted:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.CgnatActivationStarted:
                    return FiberRadiusProvisioningType.EnableCgnat;

                case ReadModel.Enums.FiberServiceWorkOrderStatus.CgnatDeactivationStarted:
                    return FiberRadiusProvisioningType.DisableCgnat;

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_PROVISIONINGTYPEUNKNOWN);
            }
        }

        private DTO.Enums.FiberServiceEventType GetSuccessEventType(FiberRadiusProvisioningType provisioningType, ReadModel.FiberService service)
        {
            switch (provisioningType)
            {
                case FiberRadiusProvisioningType.CreateUser:
                    return DTO.Enums.FiberServiceEventType.RadiusUserCreated;

                case FiberRadiusProvisioningType.DeleteUser:
                case FiberRadiusProvisioningType.RevertCreateUser:
                    return DTO.Enums.FiberServiceEventType.RadiusUserDeleted;

                case FiberRadiusProvisioningType.EnableStaticIpv4Address:
                    return DTO.Enums.FiberServiceEventType.StaticIpv4Activated;

                case FiberRadiusProvisioningType.DisableStaticIpv4Address:
                    return IsCgnatDefault(service) ? DTO.Enums.FiberServiceEventType.CgnatActivated : DTO.Enums.FiberServiceEventType.StaticIpv4Deactivated;

                case FiberRadiusProvisioningType.EnableStaticIpv6Address:
                    return DTO.Enums.FiberServiceEventType.StaticIpv6Activated;

                case FiberRadiusProvisioningType.DisableStaticIpv6Address:
                    return DTO.Enums.FiberServiceEventType.StaticIpv6Deactivated;

                case FiberRadiusProvisioningType.EnableCgnat:
                    return DTO.Enums.FiberServiceEventType.CgnatActivated;

                case FiberRadiusProvisioningType.DisableCgnat:
                    return DTO.Enums.FiberServiceEventType.CgnatDeactivated;

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_PROVISIONINGTYPEUNKNOWN);
            }
        }

        private DTO.Enums.FiberServiceEventType GetFailureEventType(FiberRadiusProvisioningType provisioningType, ReadModel.FiberService service)
        {
            switch (provisioningType)
            {
                case FiberRadiusProvisioningType.CreateUser:
                    return DTO.Enums.FiberServiceEventType.RadiusUserCreateFailed;

                case FiberRadiusProvisioningType.DeleteUser:
                case FiberRadiusProvisioningType.RevertCreateUser:
                    return DTO.Enums.FiberServiceEventType.RadiusUserDeleteFailed;

                case FiberRadiusProvisioningType.EnableStaticIpv4Address:
                    return DTO.Enums.FiberServiceEventType.StaticIpv4ActivationFailed;

                case FiberRadiusProvisioningType.DisableStaticIpv4Address:
                    return IsCgnatDefault(service) ? DTO.Enums.FiberServiceEventType.CgnatActivationFailed : DTO.Enums.FiberServiceEventType.StaticIpv4DeactivationFailed;

                case FiberRadiusProvisioningType.EnableStaticIpv6Address:
                    return DTO.Enums.FiberServiceEventType.StaticIpv6ActivationFailed;

                case FiberRadiusProvisioningType.DisableStaticIpv6Address:
                    return DTO.Enums.FiberServiceEventType.StaticIpv6DeactivationFailed;

                case FiberRadiusProvisioningType.EnableCgnat:
                    return DTO.Enums.FiberServiceEventType.CgnatActivationFailed;

                case FiberRadiusProvisioningType.DisableCgnat:
                    return DTO.Enums.FiberServiceEventType.CgnatDeactivationFailed;

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERRADIUSPROCESSING_PROVISIONINGTYPEUNKNOWN);
            }
        }

        private static bool IsCgnatDefault(ReadModel.FiberService service) => service.ConnectionTypeVariant != ReadModel.Enums.FiberServiceConnectionTypeVariant.XgsponOfFtth;

        public override void Reverse()
        {
        }

        enum FiberRadiusProvisioningType
        {
            CreateUser = 1,
            DeleteUser = 2,
            RevertCreateUser = 3,

            EnableStaticIpv6Address = 4,
            DisableStaticIpv6Address = 5,
            EnableStaticIpv4Address = 6,
            DisableStaticIpv4Address = 7,

            EnableCgnat = 8,
            DisableCgnat = 9
        }

        class ProvisioningInfo // for future use, instead of passing FiberService and FiberServiceIpProvisioningState to each method
        {
            public int FiberServiceId { get; set; }
            public int RadiusUserId { get; set; }
            public string RadiusProfile { get; set; }
            public DateTime? FiberActivatedOnUtc { get; set; }
            // ...and so on
        }

        class IpAddressAssignParams
        {
            public bool IncludeSubnet { get; private set; }
            public bool UseGeoCode { get; private set; }
            public TimeSpan ReusePeriod { get; private set; }

            public readonly static IpAddressAssignParams Ipv4 = new IpAddressAssignParams
            {
                IncludeSubnet = false,
                UseGeoCode = false,
                ReusePeriod = GetPeriodFromConfig("Fiber.Provisioning.StaticIP.Activation.ReleasedIPLockPeriod", TimeSpan.FromDays(5))
            };

            public readonly static IpAddressAssignParams Ipv6 = new IpAddressAssignParams
            {
                IncludeSubnet = true,
                UseGeoCode = true,
                ReusePeriod = GetPeriodFromConfig("Fiber.Provisioning.StaticIP.Activation.ReleasedIPLockPeriod", TimeSpan.FromDays(5))
            };

            public readonly static IpAddressAssignParams Cgnat = new IpAddressAssignParams
            {
                IncludeSubnet = false,
                UseGeoCode = true,
                ReusePeriod = GetPeriodFromConfig("Fiber.Provisioning.CGNAT.Activation.ReleasedIPLockPeriod", TimeSpan.FromDays(1))
            };

            private static TimeSpan GetPeriodFromConfig(string configKey, TimeSpan defaultPeriod)
            {
                TimeSpan period;
                if (TimeSpan.TryParse(ConfigurationManager.AppSettings.Get(configKey), CultureInfo.InvariantCulture, out period))
                {
                    return period;
                }

                return defaultPeriod;
            }

            public static IpAddressAssignParams Get(DTO.Enums.FiberServiceIpAddressType addressType)
            {
                switch (addressType)
                {
                    case DTO.Enums.FiberServiceIpAddressType.Ipv4:
                        return Ipv4;

                    case DTO.Enums.FiberServiceIpAddressType.Ipv6:
                        return Ipv6;

                    case DTO.Enums.FiberServiceIpAddressType.Cgnat:
                        return Cgnat;
                }

                return null;
            }
        }
    }
}