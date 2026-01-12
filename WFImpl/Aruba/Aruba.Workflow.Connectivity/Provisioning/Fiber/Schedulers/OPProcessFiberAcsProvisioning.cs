using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using ACS = Aruba.Interfaces.Connectivity.Acs;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberAcsProvisioning : OperationBase<DTO.ProcessFiberAcsProvisioningParameter, ReadModel.ProcessFiberAcsProvisioningResult, NullWorkflowOperationValidator<DTO.ProcessFiberAcsProvisioningParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberAcsProvisioning(DTO.ProcessFiberAcsProvisioningParameter parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private FiberAcsProvisioningHelper acsProvisioningHelper;

        private ACS.ApiClient acsApiClient = new ACS.ApiClient();

        private List<ReadModel.FiberServicePendingAcsProvisioning> failedProvisionings;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            acsProvisioningHelper = new FiberAcsProvisioningHelper(deliveryReadModelInterface, deliveryModelInterface);

            failedProvisionings = new List<ReadModel.FiberServicePendingAcsProvisioning>();

            var processingResults = new List<ReadModel.FiberAcsProvisioningProcessingResult>();
            Result = new ReadModel.ProcessFiberAcsProvisioningResult { Results = processingResults };

            try
            {
                List<ReadModel.FiberServicePendingAcsProvisioning> pendingProvisionings = deliveryReadModelInterface.GetFiberServicePendingAcsProvisionings();
                foreach (ReadModel.FiberServicePendingAcsProvisioning pendingProvisioning in pendingProvisionings)
                {
                    ReadModel.FiberAcsProvisioningProcessingResult processingResult = ProcessProvisioning(pendingProvisioning);

                    processingResults.Add(processingResult);
                    if (!processingResult.IsProcessed)
                    {
                        failedProvisionings.Add(pendingProvisioning);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACSPROCESSING_PROCESSINGFAILURE, ex);
            }

            if (processingResults.Any(result => !result.IsProcessed))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACSPROCESSING_PROCESSINGINCOMPLETE);
            }
        }

        private ReadModel.FiberAcsProvisioningProcessingResult ProcessProvisioning(ReadModel.FiberServicePendingAcsProvisioning provisioningInfo)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            FiberAcsProvisioningOperation provisioningOperation = null;
            try
            {
                FiberAcsProvisioningType provisioningType = GetProvisioningType(provisioningInfo.WorkOrderStatus);

                provisioningOperation = PerformProvisioningOperation(provisioningInfo, provisioningType);

                if (provisioningOperation.IsEffective != false)
                {
                    acsProvisioningHelper.StoreOperation(provisioningOperation);
                }

                if (provisioningOperation.IsSuccess)
                {
                    SetAcsProcessed(provisioningInfo.WorkOrderId, provisioningType);
                }
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = ex.MessageCode;
                processingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACSPROCESSING_PROVISIONINGPROCESSINGFAILURE;
                processingException = ex;
            }

            return new ReadModel.FiberAcsProvisioningProcessingResult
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

        private FiberAcsProvisioningOperation PerformProvisioningOperation(ReadModel.FiberServicePendingAcsProvisioning provisioningInfo, FiberAcsProvisioningType provisioningType)
        {
            MessageCode provisioningErrorCode = null;
            Exception provisioningException = null;

            bool? isEffective = null;
            ACS.ApiResult result = null;
            try
            {
                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(provisioningInfo.ServiceId);
                List<ReadModel.FiberServiceOperation> previousOperations = deliveryReadModelInterface.GetFiberServiceOperations(workOrderId: provisioningInfo.WorkOrderId)
                    .Operations.Where(op => string.IsNullOrWhiteSpace(op.RequestNotificationId)).ToList();

                EnsureProvisioningAllowed(provisioningInfo);

                switch (provisioningType)
                {
                    case FiberAcsProvisioningType.CreateConfiguration:
                        isEffective = !previousOperations.Any(previousOperation => previousOperation.EventType == ReadModel.Enums.FiberServiceEventType.AcsConfigurationCreated);

                        if (isEffective.Value)
                        {
                            result = acsApiClient.CreateConfiguration(
                                provisioningCode: provisioningInfo.OFServiceId,
                                profile: service.RadiusProfile,
                                pop: service.Pop,
                                kit: service.Kit,
                                svlan: service.Svlan.Value,
                                cvlan: service.Cvlan.Value,
                                isCpePresent: service.RouterTypeCode != null,
                                tenant: GetTenantPropertyValue(service.FiberServiceOrderCustomerTypeId));
                        }

                        break;

                    case FiberAcsProvisioningType.DeleteConfiguration:
                        isEffective = !previousOperations.Any(previousOperation => previousOperation.EventType == ReadModel.Enums.FiberServiceEventType.AcsConfigurationDeleted);

                        if (isEffective.Value)
                        {
                            DeleteDevices(provisioningInfo.OFServiceId);
                            result = acsApiClient.DeleteConfiguration(provisioningInfo.OFServiceId);
                        }

                        break;

                    case FiberAcsProvisioningType.RevertCreateConfiguration:
                        isEffective = !string.IsNullOrWhiteSpace(provisioningInfo.OFServiceId) && !previousOperations.Any(previousOperation => previousOperation.EventType == ReadModel.Enums.FiberServiceEventType.AcsConfigurationDeleted);

                        if (isEffective.Value)
                        {
                            DeleteDevices(provisioningInfo.OFServiceId);
                            result = acsApiClient.DeleteConfiguration(provisioningInfo.OFServiceId);
                        }

                        break;
                }

                result?.EnsureSuccess();
            }
            catch (WorkflowOperationException ex)
            {
                provisioningErrorCode = ex.MessageCode;
                provisioningException = ex.SystemException;
            }
            catch (Exception ex)
            {
                provisioningErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACSPROCESSING_PROVISIONINGOPERATIONFAILURE;
                provisioningException = ex;
            }

            return new FiberAcsProvisioningOperation
            {
                WorkOrderId = provisioningInfo.WorkOrderId,
                IsAutomaticExecution = true,
                IsEffective = isEffective,
                ProvisioningDateUtc = DateTime.UtcNow,
                ProvisioningResult = result,
                ProvisioningRequest = ParentWorkflow.Message,
                ProvisioningErrorCode = provisioningErrorCode,
                ProvisioningException = provisioningException,
                SuccessEventType = GetSuccessEventType(provisioningType),
                FailureEventType = GetFailureEventType(provisioningType)
            };
        }

        private void DeleteDevices(string ofServiceId)
        {
            ACS.ApiResult<string[]> devicesResult = acsApiClient.GetDevices(ofServiceId);
            devicesResult.EnsureSuccess();

            if (devicesResult.ResultData != null)
            {
                foreach (string deviceId in devicesResult.ResultData)
                {
                    ACS.ApiResult deleteDeviceResult = acsApiClient.DeleteDevice(deviceId);
                    deleteDeviceResult.EnsureSuccess();
                }
            }
        }

        private void EnsureProvisioningAllowed(ReadModel.FiberServicePendingAcsProvisioning provisioningInfo)
        {
            if (failedProvisionings.Any(failedProvisioning => failedProvisioning.ServiceId == provisioningInfo.ServiceId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACSPROCESSING_SERVICEPROCESSINGPENDING);
            }

            ReadModel.FiberServicePendingAcsProvisioning blockingProvisioning = failedProvisionings.FirstOrDefault(failedProvisioning => failedProvisioning.OFServiceId == provisioningInfo.OFServiceId);
            if (blockingProvisioning != null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACSPROCESSING_IDPROCESSINGPENDING.AddPar(provisioningInfo.OFServiceId, blockingProvisioning.WorkOrderCodeOLO));
            }
        }

        private void SetAcsProcessed(int workOrderId, FiberAcsProvisioningType provisioningType)
        {
            try
            {
                switch (provisioningType)
                {
                    case FiberAcsProvisioningType.CreateConfiguration:
                    case FiberAcsProvisioningType.DeleteConfiguration:
                        deliveryModelInterface.SetFiberServiceWorkOrderAcsProcessed(workOrderId, true);
                        break;

                    case FiberAcsProvisioningType.RevertCreateConfiguration:
                        deliveryModelInterface.SetFiberServiceWorkOrderAcsProcessed(workOrderId, null);
                        break;
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACSPROCESSING_PROCESSINGSTATESETFAILURE, ex);
            }
        }

        private FiberAcsProvisioningType GetProvisioningType(ReadModel.Enums.FiberServiceWorkOrderStatus workOrderStatus)
        {
            switch (workOrderStatus)
            {
                case ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAccepted:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptSuspended:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCompleted:
                    return FiberAcsProvisioningType.CreateConfiguration;

                case ReadModel.Enums.FiberServiceWorkOrderStatus.DeactivationStarted:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.DeactivationCompleted:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.DeactivationFailed:
                    return FiberAcsProvisioningType.DeleteConfiguration;

                case ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcquireFailed:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptFailed:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCancelled:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCompleteFailed:
                    return FiberAcsProvisioningType.RevertCreateConfiguration;

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACSPROCESSING_PROVISIONINGTYPEUNKNOWN);
            }
        }

        private DTO.Enums.FiberServiceEventType GetSuccessEventType(FiberAcsProvisioningType provisioningType)
        {
            switch (provisioningType)
            {
                case FiberAcsProvisioningType.CreateConfiguration:
                    return DTO.Enums.FiberServiceEventType.AcsConfigurationCreated;

                case FiberAcsProvisioningType.DeleteConfiguration:
                case FiberAcsProvisioningType.RevertCreateConfiguration:
                    return DTO.Enums.FiberServiceEventType.AcsConfigurationDeleted;

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACSPROCESSING_PROVISIONINGTYPEUNKNOWN);
            }
        }

        private DTO.Enums.FiberServiceEventType GetFailureEventType(FiberAcsProvisioningType provisioningType)
        {
            switch (provisioningType)
            {
                case FiberAcsProvisioningType.CreateConfiguration:
                    return DTO.Enums.FiberServiceEventType.AcsConfigurationCreateFailed;

                case FiberAcsProvisioningType.DeleteConfiguration:
                case FiberAcsProvisioningType.RevertCreateConfiguration:
                    return DTO.Enums.FiberServiceEventType.AcsConfigurationDeleteFailed;

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACSPROCESSING_PROVISIONINGTYPEUNKNOWN);
            }
        }

        private static string GetTenantPropertyValue(ReadModel.Enums.FiberServiceOrderCustomerType orderCustomerType)
        {
            switch (orderCustomerType)
            {
                case ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra:
                    return ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Acs.Tenant.PianetaFibra");

                default:
                    return null;
            }
        }

        public override void Reverse()
        {
        }

        enum FiberAcsProvisioningType
        {
            CreateConfiguration = 1,
            DeleteConfiguration = 2,
            RevertCreateConfiguration = 3
        }
    }
}