using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using OpenFiberChangeSetupService = Aruba.ServiceReferences.OpenFiberChangeSetupService;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPStartFiberModification : OperationBase<DTO.StartFiberModificationRequest, ReadModel.FiberProvisioningOperationResult, NullWorkflowOperationValidator<DTO.StartFiberModificationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPStartFiberModification(DTO.StartFiberModificationRequest parameter) : base(parameter) { }

        private static readonly string OperationServiceNote = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Modification.Start.NoteContent") ?? "WFStartFiberModification";

        private static readonly ReadModel.Enums.FiberServiceWorkOrderStatus[] AllowedExistingWorkOrderStatuses = {
            ReadModel.Enums.FiberServiceWorkOrderStatus.ModificationNotStarted,
            ReadModel.Enums.FiberServiceWorkOrderStatus.ModificationFailed
        };

        private readonly ServiceManager serviceManager = new ServiceManager();
        private readonly SoapPayloadSerializer operationPayloadSerializer = SoapPayloadSerializer.ForOperation(typeof(OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStream), "OLO_ChangeSetup_OpenStream");

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private ServiceOperationHelper serviceOperationHelper;
        private ServiceProvisioningLock provisioningLock;

        private DateTime processingDateUtc;
        private bool isAutomaticExecution;
        private int serviceId;
        private ReadModel.FiberService service;
        private int? workOrderId;
        private string workOrderCodeOLO;
        private int orderId;
        private ProvisioningOperation provisioningOperation;
        private int? serviceOperationId;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);
            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;
            isAutomaticExecution = string.IsNullOrWhiteSpace(Parameter.Operator);
            serviceId = Parameter.ServiceId;

            try
            {
                provisioningLock.Set(serviceId);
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
            service = deliveryReadModelInterface.GetFiberService(serviceId);

            if (service.InternalStatus != ReadModel.Enums.ServiceStatuses.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERDEACTIVATION_SERVICENOTACTIVE); // change
            }

            if (!isAutomaticExecution && service.InternalStatus == ReadModel.Enums.ServiceStatuses.NotActive) // change
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_ACTIVATIONORDERNOTPROCESSED); // change
            }

            ReadModel.FiberServiceWorkOrder existingWorkOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(serviceId, DTO.Enums.FiberServiceWorkOrderType.Modification);
            if (existingWorkOrder != null)
            {
                if (!AllowedExistingWorkOrderStatuses.Contains(existingWorkOrder.Status))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERDEACTIVATION_DEACTIVATIONALREADYSTARTED); // change
                }

                if (existingWorkOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.ModificationNotStarted)
                {
                    workOrderId = existingWorkOrder.WorkOrderId;
                    workOrderCodeOLO = existingWorkOrder.OrderCodeOLO;
                }

                orderId = existingWorkOrder.OrderId.Value; // ??
            }
            else
            {
                if (!Parameter.ModificationOrderId.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_ACTIVATIONORDERNOTSPECIFIED); // change
                }

                orderId = Parameter.ModificationOrderId.Value;
            }

            if (!workOrderId.HasValue)
            {
                workOrderCodeOLO = GenerateOLOCode();
                workOrderId = CreateWorkOrder();
            }
        }

        private void ProcessProvisioningResult()
        {
            StoreOperation(false);

            SaveProvisioningResult();

            if (!isAutomaticExecution && Result.IsProvisioningSuccess)
            {
                AddOperationServiceNote();
            }

            StoreOperation(true);
        }

        private void SaveProvisioningResult()
        {
            try
            {
                deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId.Value, DTO.Enums.FiberServiceWorkOrderStatus.ModificationStarted, processingDateUtc);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }
        }

        private ProvisioningOperation SendProvisioningRequest(OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStream_Req request)
        {
            OpenFiberChangeSetupService.Response response;

            OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStreamClient changeSetupService = serviceManager.GetOpenFiberChangeSetupService();

            try
            {
                response = changeSetupService.OLO_ChangeSetup_OpenStream(request);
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

        private OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStream_Req CreateProvisioningRequest() => new OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStream_Req
        {
            CODICE_OPERATORE = OpenFiberProvisioningConstants.OperatorCode,
            CODICE_ORDINE_OLO = workOrderCodeOLO,
            DATA_NOTIFICA = processingDateUtc.ToLocalTime(),
            ID_NOTIFICA = GetNextNotificationId(),
            ID_RISORSA = service.OFResourceId,
            PROFILO = ""
        };

        private int CreateWorkOrder()
        {
            return deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                OrderCodeOLO = workOrderCodeOLO,
                Type = DTO.Enums.FiberServiceWorkOrderType.Modification,
                FiberServiceId = serviceId,
                OrderId = orderId,
                StartDateUtc = processingDateUtc,
                Status = DTO.Enums.FiberServiceWorkOrderStatus.ModificationNotStarted
            });
        }

        private void StoreOperation(bool isProcessingFinished)
        {
            try
            {
                serviceOperationId = serviceOperationHelper.StoreOperation(serviceOperationId, workOrderId.Value, GetOperationEventType(), GetCurrentOperation(isProcessingFinished));
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONSTOREFAILURE, ex);
            }
        }

        private void StoreError(Exception error, MessageCode errorCode = null)
        {
            if (!workOrderId.HasValue) return;
            if (errorCode == null) errorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONFAILURE;

            try
            {
                DTO.Enums.FiberServiceEventType operationEventType = GetOperationEventType();
                ReadModel.FiberServiceOperation previousOperation = null;
                if (operationEventType == DTO.Enums.FiberServiceEventType.ActivationRequestFailed && isAutomaticExecution)
                {
                    previousOperation = GetPreviousOperation();
                }

                serviceOperationHelper.StoreOperation(serviceOperationId, workOrderId.Value, operationEventType, GetCurrentOperation(false, ProcessingErrorUtility.GetDescription(errorCode, error)), previousOperation);
            }
            catch
            {
                // we can't do anything in this case...
            }
        }

        private DTO.Enums.FiberServiceEventType GetOperationEventType() => provisioningOperation != null
            ? DTO.Enums.FiberServiceEventType.LineModificationRequestSent
            : DTO.Enums.FiberServiceEventType.LineModificationRequestFailed;

        private DTO.FiberServiceOperation GetCurrentOperation(bool isSuccess, string details = null) => new DTO.FiberServiceOperation
        {
            RequestDateUtc = processingDateUtc,
            RequestNotificationId = provisioningOperation?.Request?.ID_NOTIFICA,
            RequestNotificationDateUtc = processingDateUtc,
            RequestSuccess = provisioningOperation != null,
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
            .FirstOrDefault(op => op.EventType == ReadModel.Enums.FiberServiceEventType.LineModificationRequestSent || op.EventType == ReadModel.Enums.FiberServiceEventType.LineModificationRequestFailed);

        private string GenerateOLOCode()
        {
            int modificationNumber = deliveryReadModelInterface.GetFiberServiceWorkOrders(serviceId, DTO.Enums.FiberServiceWorkOrderType.Modification, null, orderId).Count + 1;

            return modificationNumber == 1
                ? $"{OpenFiberProvisioningConstants.OperatorCode}_{orderId}"
                : $"{OpenFiberProvisioningConstants.OperatorCode}_{orderId}_{modificationNumber}";
        }

        private string GetNextNotificationId()
        {
            int requestNumber = workOrderId.HasValue
                ? deliveryReadModelInterface.GetFiberServiceOperations(null, workOrderId.Value, DTO.Enums.FiberServiceEventType.LineModificationRequestSent, null).Count + 1
                : 1;

            return $"{workOrderCodeOLO}_STARTMODIFICATION_{requestNumber}";
        }

        private void AddOperationServiceNote()
        {
            try
            {
                deliveryModelInterface.InsertServiceNote(serviceId, OperationServiceNote, Parameter.Operator);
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
            public OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStream_Req Request { get; set; }
            public OpenFiberChangeSetupService.Response Response { get; set; }

            public OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStreamRequest WrappedRequest => new OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStreamRequest(Request);
            public OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStreamResponse WrappedResponse => new OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStreamResponse(Response);

            public bool IsSuccess => Response.ESITO == "0";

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