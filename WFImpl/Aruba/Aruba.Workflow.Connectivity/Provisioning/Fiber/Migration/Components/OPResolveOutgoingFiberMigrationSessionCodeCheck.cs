using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using OpenFiberDonatingMigrationService = Aruba.ServiceReferences.OpenFiberDonatingMigrationService;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPResolveOutgoingFiberMigrationSessionCodeCheck : OperationBase<DTO.ResolveOutgoingFiberMigrationSessionCodeCheckRequest, ReadModel.FiberProvisioningOperationResult, NullWorkflowOperationValidator<DTO.ResolveOutgoingFiberMigrationSessionCodeCheckRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPResolveOutgoingFiberMigrationSessionCodeCheck(DTO.ResolveOutgoingFiberMigrationSessionCodeCheckRequest parameter) : base(parameter) { }

        private static readonly string OperationPassedNoteContent = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.OutgoingMigration.SessioneCodeCheck.PassedNoteContent") ?? "WFResolveOutgoingFiberMigrationSessionCodeCheck";
        private static readonly string OperationNotPassedNoteContent = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.OutgoingMigration.SessioneCodeCheck.NotPassedNoteContent") ?? "WFResolveOutgoingFiberMigrationSessionCodeCheck";

        private static readonly ResultReason[] AllowedResultReasons =
        {
            new ResultReason { Code = "Y09", Message = "Campo Directory Number 1 ERRATO" },
            new ResultReason { Code = "Y10", Message = "Campo Directory Number 2 ERRATO" },
            new ResultReason { Code = "Y11", Message = "Campo Directory Number 3 ERRATO" },
            new ResultReason { Code = "Y12", Message = "Campo Directory Number 4 ERRATO" },
            new ResultReason { Code = "Y13", Message = "Campo Directory Number 5 ERRATO" },
            new ResultReason { Code = "Y14", Message = "Campo Directory Number 6 ERRATO" },
            new ResultReason { Code = "Y15", Message = "Campo Directory Number 7 ERRATO" },
            new ResultReason { Code = "Y16", Message = "Campo Directory Number 8 ERRATO" },
            new ResultReason { Code = "Y17", Message = "Campo Directory Number 9 ERRATO" },
            new ResultReason { Code = "Y18", Message = "Campo Directory Number 10 ERRATO" },
            new ResultReason { Code = "Y19", Message = "Codice sessione inesistente" },
            new ResultReason { Code = "Y20", Message = "Codice sessione rifiutato in Fase 2" },
            new ResultReason { Code = "Y21", Message = "Codice sessione scaduto" },
            new ResultReason { Code = "Y22", Message = "Codice sessione incongruente con il codice di migrazione" }
        };

        private readonly ServiceManager serviceManager = new ServiceManager();
        private readonly SoapPayloadSerializer operationPayloadSerializer = SoapPayloadSerializer.ForOperation(typeof(OpenFiberDonatingMigrationService.DonatingMigrationService), "Don_Check_sessione");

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

                provisioningOperation = SendProvisioningRequest(CreateProvisioningRequest());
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
            migrationData = deliveryReadModelInterface.GetFiberServiceMigration(migrationId);

            if (migrationData.WorkOrderStatus != ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationOutWhsVerifyRequested)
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
                ? DTO.Enums.FiberServiceWorkOrderStatus.MigrationOutWhsInProgress
                : DTO.Enums.FiberServiceWorkOrderStatus.MigrationOutWhsVerifyFailed;

            DateTime? workOrderEndDateUtc = Parameter.Result
                ? null
                : (DateTime?)processingDateUtc;

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.UpdateFiberServiceWorkOrder(migrationData.WorkOrderId.Value, newWorkOrderStatus, processingDateUtc, workOrderEndDateUtc);
                deliveryModelInterface.SetFiberServiceMigrationStateReason(migrationId, resultReason?.Code, resultReason?.Message, processingDateUtc);

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }
        }

        private ProvisioningOperation SendProvisioningRequest(OpenFiberDonatingMigrationService.Don_Check_sessione_Req_Type request)
        {
            OpenFiberDonatingMigrationService.Don_Resp_Type response;
            try
            {
                response = serviceManager.GetOpenFiberDonatingMigrationService().Don_Check_sessione(request);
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

        private OpenFiberDonatingMigrationService.Don_Check_sessione_Req_Type CreateProvisioningRequest() => new OpenFiberDonatingMigrationService.Don_Check_sessione_Req_Type
        {
            CODICE_ORDINE_WHS = migrationData.RequestOrderCode,
            DATA_NOTIFICA = processingDateUtc.ToLocalTime(),
            ID_NOTIFICA = GetNextNotificationId(),
            ESITO = Parameter.Result ? OpenFiberDonatingMigrationService.enum_CheckSessione_ESITO.OK : OpenFiberDonatingMigrationService.enum_CheckSessione_ESITO.KO,
            CODICE_MOTIVAZIONE = resultReason?.Code,
            MOTIVAZIONE = resultReason?.Message,
            NOTE = !string.IsNullOrWhiteSpace(Parameter.Note) ? Parameter.Note : null
        };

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
            ? DTO.Enums.FiberServiceEventType.MigrationOutSessionCheckPassed
            : DTO.Enums.FiberServiceEventType.MigrationOutSessionCheckFailed;

        private DTO.FiberServiceOperation GetCurrentOperation(bool isSuccess, string details = null) => new DTO.FiberServiceOperation
        {
            RequestDateUtc = processingDateUtc,
            RequestNotificationId = provisioningOperation?.Request?.ID_NOTIFICA,
            RequestNotificationDateUtc = processingDateUtc,
            RequestSuccess = provisioningOperation != null,
            RequestReasonCode = resultReason?.Code,
            RequestReasonMessage = resultReason?.Message,
            RequestPayload = operationPayloadSerializer.SerializeRequestToXml(provisioningOperation?.WrappedRequest),
            RequestContent = operationPayloadSerializer.SerializePayloadToJson(provisioningOperation?.Request),
            ResponseSuccess = Result?.IsProvisioningSuccess ?? false,
            ResponseReasonCode = Result?.ProvisioningResultCode,
            ResponseReasonMessage = Result?.ProvisioningResultMessage,
            ResponsePayload = operationPayloadSerializer.SerializeResponseToXml(provisioningOperation?.WrappedResponse),
            ResponseContent = operationPayloadSerializer.SerializePayloadToJson(provisioningOperation?.Response),
            ProcessingSessionId = ParentWorkflow.Message.SessionID,
            ProcessingMessageId = ParentWorkflow.Message.MessageId,
            ProcessingManualExecution = true,
            ProcessingAttempt = 1,
            ProcessingSuccess = isSuccess,
            ProcessingDetails = details
        };

        private string GetNextNotificationId()
        {
            int requestNumber = deliveryReadModelInterface.GetFiberServiceOperations(workOrderId: migrationData.WorkOrderId.Value)
                .Operations
                .Where(operation => (operation.EventType == ReadModel.Enums.FiberServiceEventType.MigrationOutSessionCheckPassed || operation.EventType == ReadModel.Enums.FiberServiceEventType.MigrationOutSessionCheckFailed)
                    && operation.RequestSuccess)
                .Count() + 1;

            return $"{migrationData.RequestOrderCode}_SESSIONCHECK_{requestNumber}";
        }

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
            public OpenFiberDonatingMigrationService.Don_Check_sessione_Req_Type Request { get; set; }
            public OpenFiberDonatingMigrationService.Don_Resp_Type Response { get; set; }

            public OpenFiberDonatingMigrationService.Request WrappedRequest => new OpenFiberDonatingMigrationService.Request(Request);
            public OpenFiberDonatingMigrationService.Response WrappedResponse => new OpenFiberDonatingMigrationService.Response(Response);

            public bool IsSuccess => Response.ESITO == OpenFiberDonatingMigrationService.enum_Response_ESITO.Item0;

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

        class ResultReason
        {
            public string Code { get; set; }
            public string Message { get; set; }
        }
    }
}