using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Olo2olo = Aruba.Interfaces.Connectivity.Olo2olo;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPStartIncomingFiberMigration : OperationBase<DTO.StartIncomingFiberMigrationRequest, ReadModel.FiberProvisioningOperationResult, NullWorkflowOperationValidator<DTO.StartIncomingFiberMigrationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPStartIncomingFiberMigration(DTO.StartIncomingFiberMigrationRequest parameter) : base(parameter) { }

        private static readonly string OperationServiceNote = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.IncomingMigration.Start.NoteContent") ?? "WFStartIncomingFiberMigration";

        private static readonly ReadModel.Enums.FiberServiceWorkOrderStatus[] CreateNewMigrationWorkOrderStatuses = {
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oFormalVerifyNotPerformed,
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oFormalVerifyFailed,
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oMgmtVerifyFailed,
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oCancelled
        };

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        private ServiceOperationHelper serviceOperationHelper;
        private MigrationProvisioningLock provisioningLock;

        private readonly Olo2olo.ApiClient olo2oloApiClient = new Olo2olo.ApiClient();

        private DateTime processingDateUtc;
        private bool isAutomaticExecution;
        private int migrationId;
        private ReadModel.FiberServiceMigration migrationData;
        private int? serviceId;
        private int? workOrderId;
        private int orderId;
        private ProvisioningOperation provisioningOperation;
        private int? serviceOperationId;

        private bool changeInternalStatusOnError = false;
        private bool isAlreadyProcessed = false;
        private bool createNewMigration = false;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            provisioningLock = new MigrationProvisioningLock(deliveryModelInterface);
            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;
            isAutomaticExecution = Parameter.IsAutomaticRequest;

            changeInternalStatusOnError = isAutomaticExecution;

            try
            {
                migrationId = GetMigrationId();

                provisioningLock.Set(migrationId);
                SetProvisioningContext();

                if (isAlreadyProcessed)
                {
                    Result = new ReadModel.FiberProvisioningOperationResult { IsProvisioningSuccess = true };
                    return;
                }

                SaveNewMigrationData();

                provisioningOperation = SendProvisioningRequest();
                Result = provisioningOperation.ToResult();

                ProcessProvisioningResult();

                provisioningOperation.EnsureSuccess();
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

        private int GetMigrationId()
        {
            int migrationId;

            if (Parameter.IsAutomaticRequest)
            {
                int activationOrderId = Parameter.ActivationOrderId.Value;

                List<ReadModel.FiberServiceMigration> matchingMigrations = deliveryReadModelInterface.GetFiberServiceMigrations(
                    migrationType: DTO.Enums.FiberServiceMigrationType.IncomingOlo2oloPhase,
                    orderId: activationOrderId
                ).Migrations;

                if (matchingMigrations.Count != 1)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_MIGRATIONORDERAMBIGOUS.AddPar(activationOrderId));
                }

                migrationId = matchingMigrations[0].MigrationId;
            }
            else
            {
                migrationId = Parameter.MigrationId.Value;
            }

            return migrationId;
        }

        private void SetProvisioningContext()
        {
            migrationData = deliveryReadModelInterface.GetFiberServiceMigration(migrationId);
            serviceId = migrationData.ServiceId.Value;
            orderId = migrationData.OrderId.Value;

            ReadModel.FiberServiceWorkOrder existingWorkOrder = null;
            if (migrationData.WorkOrderId.HasValue)
            {
                existingWorkOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(migrationData.WorkOrderId.Value);
            }

            if (existingWorkOrder != null)
            {
                if (!migrationData.RequestedOnUtc.HasValue)
                {
                    if (existingWorkOrder.Status != ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oNotStarted)
                    {
                        if (Parameter.IsAutomaticRequest)
                        {
                            isAlreadyProcessed = true;
                        }
                        else
                        {
                            throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_OPERATIONNOTALLOWED.AddPar(existingWorkOrder.Status));
                        }
                    }

                    workOrderId = existingWorkOrder.WorkOrderId;
                }
                else if (Parameter.IsAutomaticRequest)
                {
                    isAlreadyProcessed = true;
                }
                else if (existingWorkOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oNotStarted)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_MIGRATIONALREADYSTARTED.AddPar(migrationData.RequestOrderCode ?? "unknown"));
                }
                else if (CreateNewMigrationWorkOrderStatuses.Contains(existingWorkOrder.Status))
                {
                    if (migrationData.RetriedMigrationId.HasValue)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_MIGRATIONALREADYRETRIED.AddPar(migrationData.RetriedMigrationId.Value));
                    }

                    if (migrationData.ConnectivityServiceStatus == ReadModel.Enums.ConnectivityServiceStatus.ActivationCancelled)
                    {
                        ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(orderId);
                        if (orderInfo.IsCanceled)
                        {
                            throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_ACTIVATIONORDERCANCELED);
                        }
                    }

                    createNewMigration = true;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_OPERATIONNOTALLOWED.AddPar(existingWorkOrder.Status));
                }
            }

            if (!Parameter.IsAutomaticRequest)
            {
                ReadModel.ServiceOrderProcessingInfo automaticOrderProcessingInfo = deliveryReadModelInterface.GetServiceOrderProcessingInfo(serviceId.Value, orderId);
                if (automaticOrderProcessingInfo == null || !automaticOrderProcessingInfo.IsCompleted)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_ORDERAUTOPROCESSINGNOTFINISHED);
                }
            }
        }

        private void ProcessProvisioningResult()
        {
            SaveProvisioningResult();
            changeInternalStatusOnError = false;

            if (!isAutomaticExecution && Result.IsProvisioningSuccess)
            {
                AddOperationServiceNote();
            }
        }

        private void SaveProvisioningResult()
        {
            string olo2oloOrderCode = provisioningOperation.Result?.ResultData;
            DTO.Enums.ServiceStatus internalServiceStatus = Result.IsProvisioningSuccess ? DTO.Enums.ServiceStatus.Activating : DTO.Enums.ServiceStatus.ActivatingError;

            if (Result.IsProvisioningSuccess)
            {
                try
                {
                    deliveryModelInterface.SetFiberServiceMigrationRequestOrder(migrationId, olo2oloOrderCode, processingDateUtc, processingDateUtc);
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
                }
            }

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceConnectivityStatus(serviceId.Value, DTO.Enums.ConnectivityServiceStatus.Activating);
                deliveryModelInterface.SetFiberServiceInternalStatus(serviceId.Value, internalServiceStatus, processingDateUtc);

                if (Result.IsProvisioningSuccess)
                {
                    deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId.Value, DTO.Enums.FiberServiceWorkOrderStatus.MigrationInO2oStarted, processingDateUtc);
                    deliveryModelInterface.SetFiberServiceMigrationStateReason(migrationId, null, null, processingDateUtc);
                    deliveryModelInterface.SetFiberServiceWorkOrderOloCode(workOrderId.Value, olo2oloOrderCode);

                    serviceOperationId = serviceOperationHelper.StoreOperation(null, workOrderId.Value, GetOperationEventType(), GetCurrentOperation(true));
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }
        }

        private void SaveNewMigrationData()
        {
            bool updateMigrationData = Parameter.NewMigrationData != null;
            bool createWorkOrder = !workOrderId.HasValue;

            var newMigrationData = new DTO.FiberServiceMigration
            {
                ServiceId = migrationData.ServiceId,
                OrderId = migrationData.OrderId,
                CowCode = migrationData.CowCode,
                CorCode = migrationData.CorCode,
                CosCode = migrationData.CosCode,
                MigrationCodeChecksum = migrationData.MigrationCodeChecksum,
                DirectoryNumbers = migrationData.DirectoryNumbers
            };

            if (updateMigrationData)
            {
                newMigrationData.CowCode = Parameter.NewMigrationData.CowCode;
                newMigrationData.CorCode = Parameter.NewMigrationData.CorCode;
                newMigrationData.CosCode = Parameter.NewMigrationData.CosCode;
                newMigrationData.MigrationCodeChecksum = null;
                newMigrationData.DirectoryNumbers = Parameter.NewMigrationData.DirectoryNumbers;
            }

            string temporaryO2OCode = null;
            if (createWorkOrder)
            {
                temporaryO2OCode = GenerateTemporaryO2OCode();
            }

            if (createWorkOrder || createNewMigration || updateMigrationData)
            {
                try
                {
                    deliveryModelInterface.BeginTransaction();

                    if (createNewMigration)
                    {
                        int oldMigrationId = migrationId;
                        migrationId = deliveryModelInterface.CreateFiberServiceMigration(DTO.Enums.FiberServiceMigrationType.IncomingOlo2oloPhase, newMigrationData, processingDateUtc);
                        deliveryModelInterface.SetFiberServiceMigrationRetried(oldMigrationId, migrationId);
                    }
                    else if (updateMigrationData)
                    {
                        deliveryModelInterface.UpdateFiberServiceMigration(migrationId, newMigrationData, processingDateUtc);
                    }

                    if (createWorkOrder || createNewMigration)
                    {
                        workOrderId = CreateWorkOrder(temporaryO2OCode);
                        deliveryModelInterface.SetFiberServiceMigrationWorkOrderId(migrationId, workOrderId.Value, processingDateUtc);
                    }

                    deliveryModelInterface.CommitTransaction();
                }
                catch (Exception ex)
                {
                    deliveryModelInterface.RollbackTransaction();

                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
                }
            }

            if (createNewMigration || updateMigrationData)
            {
                migrationData = deliveryReadModelInterface.GetFiberServiceMigration(migrationId);
            }
        }

        private ProvisioningOperation SendProvisioningRequest()
        {
            Olo2olo.ApiResult<string> result = olo2oloApiClient.CreateMigration(migrationData.CowCode, migrationData.CorCode, migrationData.CosCode, migrationData.DirectoryNumbers);

            return new ProvisioningOperation
            {
                Result = result
            };
        }

        private int CreateWorkOrder(string orderCodeOlo)
        {
            var workOrderData = new DTO.FiberServiceWorkOrder
            {
                OrderCodeOLO = orderCodeOlo,
                Type = DTO.Enums.FiberServiceWorkOrderType.MigrationInO2o,
                FiberServiceId = serviceId,
                OrderId = orderId,
                StartDateUtc = processingDateUtc,
                Status = DTO.Enums.FiberServiceWorkOrderStatus.MigrationInO2oNotStarted
            };

            return deliveryModelInterface.CreateFiberServiceWorkOrder(workOrderData);
        }

        private void StoreError(Exception error, MessageCode errorCode = null)
        {
            if (changeInternalStatusOnError && serviceId.HasValue)
            {
                try
                {
                    deliveryModelInterface.SetFiberServiceInternalStatus(serviceId.Value, DTO.Enums.ServiceStatus.ActivatingError, processingDateUtc);
                }
                catch
                {
                    // just leave internal status as-is (NotActive)
                }
            }

            if (!workOrderId.HasValue) return;
            if (errorCode == null) errorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONFAILURE;

            try
            {
                DTO.Enums.FiberServiceEventType operationEventType = GetOperationEventType();
                ReadModel.FiberServiceOperation previousOperation = null;
                if (operationEventType == DTO.Enums.FiberServiceEventType.MigrationInO2oRequestFailed && isAutomaticExecution)
                {
                    previousOperation = GetPreviousOperation();
                }

                serviceOperationHelper.StoreOperation(serviceOperationId, workOrderId.Value, operationEventType, GetCurrentOperation(false, ProcessingErrorUtility.GetDescription(errorCode, error)), previousOperation);

                deliveryModelInterface.SetFiberServiceMigrationStateReason(migrationId, "error", "processing error", processingDateUtc);
            }
            catch
            {
                // we can't do anything in this case...
            }
        }

        private DTO.Enums.FiberServiceEventType GetOperationEventType() => provisioningOperation != null && provisioningOperation.IsSuccess
            ? DTO.Enums.FiberServiceEventType.MigrationInO2oRequestSent
            : DTO.Enums.FiberServiceEventType.MigrationInO2oRequestFailed;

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
            .FirstOrDefault(op => op.EventType == ReadModel.Enums.FiberServiceEventType.MigrationInO2oRequestSent || op.EventType == ReadModel.Enums.FiberServiceEventType.MigrationInO2oRequestFailed);

        private string GenerateTemporaryO2OCode()
        {
            int activationNumber = deliveryReadModelInterface.GetFiberServiceWorkOrders(serviceId, DTO.Enums.FiberServiceWorkOrderType.MigrationInO2o, null, null).Count + 1;

            return activationNumber == 1
                ? $"O2O{orderId}TMP"
                : $"O2O{orderId}TMP{activationNumber}";
        }

        private void AddOperationServiceNote()
        {
            try
            {
                deliveryModelInterface.InsertServiceNote(serviceId.Value, OperationServiceNote, Parameter.Operator);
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

        class ProvisioningOperation
        {
            public Olo2olo.ApiResult<string> Result { get; set; }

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