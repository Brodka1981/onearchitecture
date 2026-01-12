using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Olo2olo = Aruba.Interfaces.Connectivity.Olo2olo;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPCancelIncomingFiberMigration : OperationBase<DTO.CancelIncomingFiberMigrationRequest, ReadModel.FiberProvisioningOperationResult, NullWorkflowOperationValidator<DTO.CancelIncomingFiberMigrationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPCancelIncomingFiberMigration(DTO.CancelIncomingFiberMigrationRequest parameter) : base(parameter) { }

        private static readonly string OperationServiceNote = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.IncomingMigration.Cancel.NoteContent") ?? "WFCancelIncomingFiberMigration";

        private static readonly ReadModel.Enums.FiberServiceWorkOrderStatus[] AllowedMigrationWorkOrderStatuses = {
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oNotStarted,
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oFormalVerifyCompleted,
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oFormalVerifyFailed,
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oMgmtVerifyFailed,
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oFormalVerifyNotPerformed
        };

        private static readonly ReadModel.Enums.FiberServiceWorkOrderStatus[] AllowedActivationWorkOrderStatuses = {
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationNotStarted,
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcquireFailed,
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptFailed,
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCompleteFailed,
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCancelled
        };

        private static readonly ReadModel.Enums.FiberServiceWorkOrderStatus[] ImmediateCancelMigrationWorkOrderStatuses = {
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oNotStarted,
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oFormalVerifyFailed,
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oMgmtVerifyFailed
        };

        private static readonly ReadModel.Enums.FiberServiceWorkOrderStatus[] MigrationInActivationPhaseWorkOrderStatuses = {
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInWhsNotStarted,
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInWhsStarted
        };

        private readonly Olo2olo.ApiClient olo2oloApiClient = new Olo2olo.ApiClient();

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private ServiceOperationHelper serviceOperationHelper;
        private MigrationProvisioningLock provisioningLock;

        private DateTime processingDateUtc;
        private int migrationId;
        private ReadModel.FiberServiceMigration migrationData;
        private ProvisioningOperation provisioningOperation;
        private int? serviceOperationId;

        private bool isImmediateCancel;
        private bool isInActivationPhase;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            provisioningLock = new MigrationProvisioningLock(deliveryModelInterface);
            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;
            migrationId = Parameter.MigrationId;

            try
            {
                provisioningLock.Set(migrationId);
                SetProvisioningContext();

                if (!isImmediateCancel)
                {
                    provisioningOperation = SendProvisioningRequest();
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
            migrationData = deliveryReadModelInterface.GetFiberServiceMigration(migrationId);
            isInActivationPhase = migrationData.WorkOrderStatus.HasValue && MigrationInActivationPhaseWorkOrderStatuses.Contains(migrationData.WorkOrderStatus.Value);

            if (!migrationData.WorkOrderStatus.HasValue || !isInActivationPhase && !AllowedMigrationWorkOrderStatuses.Contains(migrationData.WorkOrderStatus.Value))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_OPERATIONNOTALLOWED.AddPar(migrationData.WorkOrderStatus ?? ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oNotStarted));
            }

            if (isInActivationPhase && migrationData.ActivationWorkOrderStatus.HasValue && !AllowedActivationWorkOrderStatuses.Contains(migrationData.ActivationWorkOrderStatus.Value))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_OPERATIONNOTALLOWED.AddPar(migrationData.ActivationWorkOrderStatus.Value));
            }

            if (migrationData.WorkOrderStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oNotStarted && migrationData.RequestedOnUtc.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_MIGRATIONALREADYSTARTED.AddPar(migrationData.RequestOrderCode ?? "unknown"));
            }

            if (migrationData.RetriedMigrationId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_MIGRATIONALREADYRETRIED.AddPar(migrationData.RetriedMigrationId.Value));
            }

            ReadModel.ServiceOrderProcessingInfo automaticOrderProcessingInfo = deliveryReadModelInterface.GetServiceOrderProcessingInfo(migrationData.ServiceId.Value, migrationData.OrderId.Value);
            if (automaticOrderProcessingInfo == null || !automaticOrderProcessingInfo.IsCompleted)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_ORDERAUTOPROCESSINGNOTFINISHED);
            }

            isImmediateCancel = ImmediateCancelMigrationWorkOrderStatuses.Contains(migrationData.WorkOrderStatus.Value);
        }

        private void ProcessProvisioningResult()
        {
            if (Result.IsProvisioningSuccess)
            {
                SaveProvisioningResult();

                AddOperationServiceNote();
            }
        }

        private void SaveProvisioningResult()
        {
            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.UpdateFiberServiceWorkOrder(migrationData.WorkOrderId.Value, DTO.Enums.FiberServiceWorkOrderStatus.MigrationInO2oCancelled, processingDateUtc, processingDateUtc);
                deliveryModelInterface.SetFiberServiceMigrationStateReason(migrationId, null, null, processingDateUtc);

                deliveryModelInterface.SetFiberServiceConnectivityStatus(migrationData.ServiceId.Value, DTO.Enums.ConnectivityServiceStatus.ActivationCancelled);
                deliveryModelInterface.SetFiberServiceInternalStatus(migrationData.ServiceId.Value, DTO.Enums.ServiceStatus.ActivationCanceled, processingDateUtc);

                if (isInActivationPhase)
                {
                    deliveryModelInterface.SetFiberServiceActivatingMigration(migrationData.ServiceId.Value, null);
                }

                serviceOperationId = serviceOperationHelper.StoreOperation(null, migrationData.WorkOrderId.Value, DTO.Enums.FiberServiceEventType.MigrationInCancelled, GetCurrentOperation(true));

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
            Olo2olo.ApiResult<string> result = olo2oloApiClient.CancelMigration(migrationData.RequestOrderCode, migrationData.CowCode, migrationData.CorCode, migrationData.CosCode, migrationData.DirectoryNumbers);

            return new ProvisioningOperation
            {
                Result = result
            };
        }

        private void StoreError(Exception error, MessageCode errorCode = null)
        {
            if (!migrationData.WorkOrderId.HasValue) return;
            if (errorCode == null) errorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONFAILURE;

            try
            {
                serviceOperationHelper.StoreOperation(serviceOperationId, migrationData.WorkOrderId.Value, DTO.Enums.FiberServiceEventType.MigrationInCancelFailed, GetCurrentOperation(false, ProcessingErrorUtility.GetDescription(errorCode, error)));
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
            ProcessingManualExecution = true,
            ProcessingAttempt = 1,
            ProcessingSuccess = isSuccess,
            ProcessingDetails = details
        };

        private void AddOperationServiceNote()
        {
            try
            {
                deliveryModelInterface.InsertServiceNote(migrationData.ServiceId.Value, OperationServiceNote, Parameter.Operator);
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