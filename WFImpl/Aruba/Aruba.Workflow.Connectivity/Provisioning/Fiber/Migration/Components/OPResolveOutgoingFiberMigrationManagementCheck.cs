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
    public class OPResolveOutgoingFiberMigrationManagementCheck : OperationBase<DTO.ResolveOutgoingFiberMigrationManagementCheckRequest, ReadModel.FiberProvisioningOperationResult, NullWorkflowOperationValidator<DTO.ResolveOutgoingFiberMigrationManagementCheckRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPResolveOutgoingFiberMigrationManagementCheck(DTO.ResolveOutgoingFiberMigrationManagementCheckRequest parameter) : base(parameter) { }

        private static readonly string OperationPassedNoteContent = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.OutgoingMigration.ManagementCheck.PassedNoteContent") ?? "WFResolveOutgoingFiberMigrationManagementCheck";
        private static readonly string OperationNotPassedNoteContent = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.OutgoingMigration.ManagementCheck.NotPassedNoteContent") ?? "WFResolveOutgoingFiberMigrationManagementCheck";

        private static readonly ReadModel.Enums.FiberServiceWorkOrderStatus[] AllowedWorkOrderStatuses = {
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationOutO2oMgmtVerifyRequested,
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationOutO2oMgmtVerifyNotPerformed
        };

        private static readonly ResultReason[] AllowedResultReasons =
        {
            new ResultReason { Code = "1", Message = "Codice migrazione errato 1" },
            new ResultReason { Code = "2", Message = "Codice migrazione errato 2" },
            new ResultReason { Code = "3", Message = "Altro ordine in corso per tale utenza" },
            new ResultReason { Code = "4", Message = "Trasloco in corso" },
            new ResultReason { Code = "5", Message = "Linea in fase di trasformazione tecnica" },
            new ResultReason { Code = "6", Message = "Servizio mai richiesto" },
            new ResultReason { Code = "7", Message = "Cliente in cessazione o cessato" },
            new ResultReason { Code = "8", Message = "DN non appartenente all'OLO Donating" },
            new ResultReason { Code = "9", Message = "DN non associato all'accesso da migrare" },
            new ResultReason { Code = "10", Message = "Disservizio al cliente per incompletezza dei DN associati all'accesso*: \"servizi ancora attivi\"**" },
            new ResultReason { Code = "11", Message = "Codice segreto errato" }
        };

        private readonly Olo2olo.ApiClient olo2oloApiClient = new Olo2olo.ApiClient();

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private ServiceOperationHelper serviceOperationHelper;
        private MigrationProvisioningLock provisioningLock;

        private DateTime processingDateUtc;
        private int migrationId;
        private ReadModel.FiberServiceMigration migrationData;
        private ResultReason resultReason;
        private ProvisioningOperation provisioningOperation;
        private int? serviceOperationId;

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

                if (!Parameter.Result)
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

            if (!AllowedWorkOrderStatuses.Contains(migrationData.WorkOrderStatus.Value))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_OPERATIONNOTALLOWED.AddPar(migrationData.WorkOrderStatus));
            }

            if (!Parameter.Result)
            {
                resultReason = AllowedResultReasons.FirstOrDefault(reason => reason.Code == Parameter.ResultReasonCode);
                if (resultReason == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_OPERATIONREASONNOTVALID.AddPar(Parameter.ResultReasonCode ?? "null"));
                }
            }
        }

        private void ProcessProvisioningResult()
        {
            StoreOperation(false);

            if (Result.IsProvisioningSuccess)
            {
                SaveProvisioningResult();

                AddOperationServiceNote();
            }

            StoreOperation(true);
        }

        private void SaveProvisioningResult()
        {
            DTO.Enums.FiberServiceWorkOrderStatus newWorkOrderStatus = Parameter.Result
                ? DTO.Enums.FiberServiceWorkOrderStatus.MigrationOutO2oMgmtVerifyCompleted
                : DTO.Enums.FiberServiceWorkOrderStatus.MigrationOutO2oMgmtVerifyFailed;

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.UpdateFiberServiceWorkOrder(migrationData.WorkOrderId.Value, newWorkOrderStatus, processingDateUtc, processingDateUtc);
                deliveryModelInterface.SetFiberServiceMigrationStateReason(migrationId, resultReason?.Code, resultReason?.Message, processingDateUtc);

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }
        }

        private ProvisioningOperation SendProvisioningRequest()
        {
            Olo2olo.ApiResult<bool> result = olo2oloApiClient.SendManagementError(migrationData.RequestOrderCode, resultReason.Code, Parameter.Note);

            return new ProvisioningOperation
            {
                Result = result
            };
        }

        private void StoreOperation(bool isProcessingFinished)
        {
            try
            {
                serviceOperationId = serviceOperationHelper.StoreOperation(serviceOperationId, migrationData.WorkOrderId.Value, GetOperationEventType(), GetCurrentOperation(isProcessingFinished));
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONSTOREFAILURE, ex);
            }
        }

        private void StoreError(Exception error, MessageCode errorCode = null)
        {
            if (!migrationData.WorkOrderId.HasValue) return;
            if (errorCode == null) errorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONFAILURE;

            try
            {
                serviceOperationHelper.StoreOperation(serviceOperationId, migrationData.WorkOrderId.Value, GetOperationEventType(), GetCurrentOperation(false, ProcessingErrorUtility.GetDescription(errorCode, error)));
            }
            catch
            {
                // we can't do anything in this case...
            }
        }

        private DTO.Enums.FiberServiceEventType GetOperationEventType() => Parameter.Result
            ? DTO.Enums.FiberServiceEventType.MigrationOutManagementCheckPassed
            : DTO.Enums.FiberServiceEventType.MigrationOutManagementCheckFailed;

        private DTO.FiberServiceOperation GetCurrentOperation(bool isSuccess, string details = null) => new DTO.FiberServiceOperation
        {
            RequestDateUtc = processingDateUtc,
            RequestSuccess = provisioningOperation != null,
            RequestReasonCode = resultReason?.Code,
            RequestReasonMessage = resultReason?.Message,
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
            if (!migrationData.ServiceId.HasValue) return;

            string content = Parameter.Result ? OperationPassedNoteContent : OperationNotPassedNoteContent;

            try
            {
                deliveryModelInterface.InsertServiceNote(migrationData.ServiceId.Value, content, Parameter.Operator);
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
            public Olo2olo.ApiResult<bool> Result { get; set; }

            public void EnsureSuccess() => Result.EnsureSuccess();

            public bool IsSuccess => Result.IsSuccess;

            public ReadModel.FiberProvisioningOperationResult ToResult() => new ReadModel.FiberProvisioningOperationResult
            {
                IsProvisioningSuccess = Result.IsSuccess,
                ProvisioningResultCode = Result != null && !Result.IsSuccess ? $"HTTP{(int)Result.ResponseStatus}" : null,
                ProvisioningResultMessage = Result != null && !Result.IsSuccess ? $"HTTP{(int)Result.ResponseStatus} - {Result.ResponseStatus}" : null
            };
        }

        class ResultReason
        {
            public string Code { get; set; }
            public string Message { get; set; }
        }
    }
}