using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Activation.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using OpenFiberRecipientMigrationService = Aruba.ServiceReferences.OpenFiberRecipientMigrationService;
using OpenFiberStatusUpdateService = Aruba.ServiceReferences.OpenFiberStatusUpdateService;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPResumeFiberActivation : OperationBase<DTO.ResumeFiberActivationRequest, ReadModel.FiberProvisioningOperationResult, NullWorkflowOperationValidator<DTO.ResumeFiberActivationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPResumeFiberActivation(DTO.ResumeFiberActivationRequest parameter) : base(parameter) { }

        private static readonly string OperationServiceNote = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Activation.Resume.NoteContent") ?? "WFResumeFiberActivation";

        private static readonly ReadModel.Enums.FiberServiceWorkOrderStatus[] AllowedWorkOrderStatuses = {
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptSuspended,
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcquireSuspended
        };

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private ActivationOperationHelper activationOperationHelper;
        private ServiceOperationHelper serviceOperationHelper;
        private ServiceProvisioningLock provisioningLock;

        private DateTime processingDateUtc;
        private bool isMigration;
        private int serviceId;
        private DateTime? newActivationAppointmentDate;
        private DTO.ResumeFiberActivationRequestContactData newContactData;
        private ReadModel.FiberService service;
        private ReadModel.FiberServiceWorkOrder workOrder;
        private ProvisioningOperation provisioningOperation;
        private int? serviceOperationId;
        private string note;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);
            activationOperationHelper = new ActivationOperationHelper(deliveryReadModelInterface);
            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;
            serviceId = Parameter.ServiceId;
            note = Parameter.Note;

            try
            {
                provisioningLock.Set(serviceId);
                SetProvisioningContext();

                SaveAdditionalData();

                provisioningOperation = SendProvisioningRequest(CreateProvisioningRequest());
                Result = provisioningOperation.ToResult();

                ProcessProvisioningResult();

                provisioningOperation.EnsureSuccess();
                provisioningLock.Release();

                SendNotifications();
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
            workOrder = activationOperationHelper.GetCurrentWorkOrder(serviceId, AllowedWorkOrderStatuses);
            service = deliveryReadModelInterface.GetFiberService(serviceId);
            isMigration = service.ActivationType.IsMigration();

            newActivationAppointmentDate = isMigration ? Parameter.NewActivationAppointmentDate : null;
            newContactData = Parameter.NewContactData;
        }

        private void ProcessProvisioningResult()
        {
            StoreOperation(false);

            if (Result.IsProvisioningSuccess)
            {
                SaveProvisioningResult();

                if (!Parameter.IsCustomerRequest)
                {
                    AddOperationServiceNote();
                }
            }

            StoreOperation(true);
        }

        private void SaveProvisioningResult()
        {
            DTO.Enums.FiberServiceWorkOrderStatus newWorkOrderStatus = workOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptSuspended
                ? DTO.Enums.FiberServiceWorkOrderStatus.ActivationAccepted
                : DTO.Enums.FiberServiceWorkOrderStatus.ActivationAcquired;

            DTO.Enums.FiberServiceActivationAppointmentStatus newActivationAppointmentStatus = isMigration
                ? DTO.Enums.FiberServiceActivationAppointmentStatus.MigrationAutoConfirmed
                : DTO.Enums.FiberServiceActivationAppointmentStatus.DeliveryNotConfirmed;

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceConnectivityStatus(serviceId, DTO.Enums.ConnectivityServiceStatus.Activating);
                deliveryModelInterface.SetFiberServiceInternalStatus(serviceId, DTO.Enums.ServiceStatus.Activating, processingDateUtc);

                deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrder.WorkOrderId, newWorkOrderStatus, processingDateUtc);

                deliveryModelInterface.SetFiberServiceActivationAppointmentDate(serviceId, newActivationAppointmentDate ?? service.ActivationAppointmentDate, newActivationAppointmentStatus);

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }
        }

        private void SaveAdditionalData()
        {
            try
            {
                if (newContactData != null)
                {
                    deliveryModelInterface.SetFiberServiceContactData(serviceId, newContactData.FirstName, newContactData.LastName, newContactData.PhoneNumber, newContactData.PhoneCountryCode);
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }
        }

        private ProvisioningOperation SendProvisioningRequest(object request)
        {
            switch (service.ActivationType)
            {
                case ReadModel.Enums.FiberServiceActivationType.Migration:
                    var migSerializer = SoapPayloadSerializer.ForOperation(typeof(OpenFiberRecipientMigrationService.RecipientMigrationService), "Rec_StatusUpdateMig");
                    var migRequest = (OpenFiberRecipientMigrationService.Rec_StatusUpdateMig_Req_Type)request;
                    var migResponse = activationOperationHelper.SendProvisioningRequest(serviceManager => serviceManager.GetOpenFiberRecipientMigrationService().Rec_StatusUpdateMig(migRequest));
                    return ProvisioningOperation.Create(migRequest, migResponse, migSerializer);

                default:
                    var stdSerializer = SoapPayloadSerializer.ForOperation(typeof(OpenFiberStatusUpdateService.OLO_StatusUpdate), "OLO_StatusUpdate");
                    var stdRequest = (OpenFiberStatusUpdateService.OLO_StatusUpdate_Req)request;
                    var stdResponse = activationOperationHelper.SendProvisioningRequest(serviceManager => serviceManager.GetOpenFiberStatusUpdateService().OLO_StatusUpdate(stdRequest));
                    return ProvisioningOperation.Create(stdRequest, stdResponse, stdSerializer);
            }
        }

        private object CreateProvisioningRequest()
        {
            string contactFirstName;
            string contactLastName;
            string contactPhoneNumber;

            if (newContactData != null)
            {
                contactFirstName = newContactData.FirstName;
                contactLastName = newContactData.LastName;
                contactPhoneNumber = newContactData.PhoneNumber;
            }
            else
            {
                contactFirstName = service.ContactFirstName;
                contactLastName = service.ContactLastName;
                contactPhoneNumber = service.ContactPhoneNumber.ToString();
            }

            switch (service.ActivationType)
            {
                case ReadModel.Enums.FiberServiceActivationType.Migration:
                    return new OpenFiberRecipientMigrationService.Rec_StatusUpdateMig_Req_Type
                    {
                        CODICE_OPERATORE_REC = OpenFiberProvisioningConstants.OperatorCode,
                        CODICE_OPERATORE_WHS = OpenFiberProvisioningConstants.WholesaleOperatorCode,
                        CODICE_ORDINE_REC = workOrder.OrderCodeOLO,
                        DATA_NOTIFICA = processingDateUtc.ToLocalTime(),
                        ID_NOTIFICA = GetNextNotificationId(),
                        AZIONE = OpenFiberRecipientMigrationService.enum_AZIONE.Item0,

                        NOME_CLIENTE = contactFirstName,
                        COGNOME_CLIENTE = contactLastName,
                        RECAPITO_TELEFONICO_CLIENTE_1 = OpenFiberRequestHelper.TrimPhoneNumber(contactPhoneNumber),

                        DATA_PREVISTA_ATTIVAZIONESpecified = true,
                        DATA_PREVISTA_ATTIVAZIONE = newActivationAppointmentDate.Value.Date,
                        ORARIO_APPUNTAMENTOSpecified = true,
                        ORARIO_APPUNTAMENTOValue = newActivationAppointmentDate.Value.TimeOfDay,
                        NOTE = note
                    };

                default:
                    return new OpenFiberStatusUpdateService.OLO_StatusUpdate_Req
                    {
                        CODICE_OPERATORE = OpenFiberProvisioningConstants.OperatorCode,
                        CODICE_ORDINE_OLO = workOrder.OrderCodeOLO,
                        DATA_NOTIFICA = processingDateUtc.ToLocalTime(),
                        ID_NOTIFICA = GetNextNotificationId(),
                        AZIONE = "0",

                        NOME_CLIENTE = contactFirstName,
                        COGNOME_CLIENTE = contactLastName,
                        RECAPITO_TELEFONICO_CLIENTE_1 = OpenFiberRequestHelper.TrimPhoneNumber(contactPhoneNumber),
                        NOTE = note
                    };
            }
        }

        private void StoreOperation(bool isProcessingFinished)
        {
            try
            {
                serviceOperationId = serviceOperationHelper.StoreOperation(serviceOperationId, workOrder.WorkOrderId, GetOperationEventType(), GetCurrentOperation(isProcessingFinished));
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONSTOREFAILURE, ex);
            }
        }

        private void StoreError(Exception error, MessageCode errorCode = null)
        {
            if (workOrder == null) return;
            if (errorCode == null) errorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONFAILURE;

            try
            {
                serviceOperationHelper.StoreOperation(serviceOperationId, workOrder.WorkOrderId, GetOperationEventType(), GetCurrentOperation(false, ProcessingErrorUtility.GetDescription(errorCode, error)));
            }
            catch
            {
                // we can't do anything in this case...
            }
        }

        private DTO.Enums.FiberServiceEventType GetOperationEventType() => provisioningOperation != null
            ? DTO.Enums.FiberServiceEventType.ActivationResumeRequestSent
            : DTO.Enums.FiberServiceEventType.ActivationResumeRequestFailed;

        private DTO.FiberServiceOperation GetCurrentOperation(bool isSuccess, string details = null)
        {
            SoapPayloadSerializer operationPayloadSerializer = provisioningOperation?.PayloadSerializer;

            return new DTO.FiberServiceOperation
            {
                RequestDateUtc = processingDateUtc,
                RequestNotificationId = provisioningOperation?.Request?.ID_NOTIFICA,
                RequestNotificationDateUtc = processingDateUtc,
                RequestSuccess = provisioningOperation != null,
                RequestReasonCode = provisioningOperation?.Request?.CODICE_MOTIVAZIONE,
                RequestReasonMessage = provisioningOperation?.Request?.MOTIVAZIONE,
                RequestPayload = operationPayloadSerializer?.SerializeRequestToXml(provisioningOperation?.WrappedRequest),
                RequestContent = operationPayloadSerializer?.SerializePayloadToJson(provisioningOperation?.Request?.Payload),
                ResponseSuccess = Result?.IsProvisioningSuccess ?? false,
                ResponseReasonCode = Result?.ProvisioningResultCode,
                ResponseReasonMessage = Result?.ProvisioningResultMessage,
                ResponsePayload = operationPayloadSerializer?.SerializeResponseToXml(provisioningOperation?.WrappedResponse),
                ResponseContent = operationPayloadSerializer?.SerializePayloadToJson(provisioningOperation?.Response?.Payload),
                ProcessingSessionId = ParentWorkflow.Message.SessionID,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingManualExecution = true,
                ProcessingAttempt = 1,
                ProcessingSuccess = isSuccess,
                ProcessingDetails = details
            };
        }

        private string GetNextNotificationId()
        {
            int requestNumber = deliveryReadModelInterface.GetFiberServiceOperations(null, workOrder.WorkOrderId, DTO.Enums.FiberServiceEventType.ActivationResumeRequestSent, null).Count + 1;
            return $"{workOrder.OrderCodeOLO}_RESUMEACTIVATION_{requestNumber}";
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

        private void SendNotifications()
        {
            if (newContactData != null && newContactData.PhoneNumber != service.ContactPhoneNumber.ToString())
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberContactDataChangeToCustomer", new DTO.FiberContactDataChangeCustomerNotification
                {
                    ServiceId = serviceId
                });
            }

            if (isMigration && service.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.Migration && newActivationAppointmentDate != null)
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberVoiceServiceEventToOperator", new DTO.FiberVoiceServiceEventOperatorNotification
                {
                    ServiceId = serviceId,
                    EventType = DTO.Enums.FiberServiceEventType.ActivationResumeRequestSent,
                    EventDate = newActivationAppointmentDate.Value
                });
            }
        }

        public override void Reverse()
        {
            provisioningLock?.Release();
        }

        class ProvisioningRequest
        {
            public string ID_NOTIFICA { get; set; }
            public string CODICE_MOTIVAZIONE { get; set; }
            public string MOTIVAZIONE { get; set; }

            public object Payload { get; set; }
        }

        class ProvisioningResponse
        {
            public bool ESITO { get; set; }
            public string CODICE_MOTIVAZIONE { get; set; }
            public string MOTIVAZIONE { get; set; }

            public object Payload { get; set; }
        }

        class ProvisioningOperation
        {
            public ProvisioningRequest Request { get; set; }
            public ProvisioningResponse Response { get; set; }

            public object WrappedRequest { get; set; }
            public object WrappedResponse { get; set; }

            public SoapPayloadSerializer PayloadSerializer { get; set; }

            public bool IsSuccess => Response.ESITO;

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

            public static ProvisioningOperation Create(OpenFiberStatusUpdateService.OLO_StatusUpdate_Req request, OpenFiberStatusUpdateService.Response response, SoapPayloadSerializer serializer) => new ProvisioningOperation
            {
                Request = new ProvisioningRequest
                {
                    ID_NOTIFICA = request.ID_NOTIFICA,
                    CODICE_MOTIVAZIONE = request.CODICE_MOTIVAZIONE,
                    MOTIVAZIONE = request.MOTIVAZIONE,

                    Payload = request
                },
                Response = new ProvisioningResponse
                {
                    ESITO = response.ESITO == "0",
                    CODICE_MOTIVAZIONE = response.CODICE_MOTIVAZIONE,
                    MOTIVAZIONE = response.MOTIVAZIONE,

                    Payload = response
                },

                WrappedRequest = new OpenFiberStatusUpdateService.OLO_StatusUpdateRequest(request),
                WrappedResponse = new OpenFiberStatusUpdateService.OLO_StatusUpdateResponse(response),

                PayloadSerializer = serializer
            };

            public static ProvisioningOperation Create(OpenFiberRecipientMigrationService.Rec_StatusUpdateMig_Req_Type request, OpenFiberRecipientMigrationService.Rec_Response_Type response, SoapPayloadSerializer serializer) => new ProvisioningOperation
            {
                Request = new ProvisioningRequest
                {
                    ID_NOTIFICA = request.ID_NOTIFICA,
                    CODICE_MOTIVAZIONE = request.CODICE_MOTIVAZIONE,
                    MOTIVAZIONE = request.MOTIVAZIONE,

                    Payload = request
                },
                Response = new ProvisioningResponse
                {
                    ESITO = response.ESITO == OpenFiberRecipientMigrationService.enum_Response_ESITO.Item0,
                    CODICE_MOTIVAZIONE = response.CODICE_MOTIVAZIONE,
                    MOTIVAZIONE = response.MOTIVAZIONE,

                    Payload = response
                },

                WrappedRequest = new OpenFiberRecipientMigrationService.StatusUpdateMig_Request(request),
                WrappedResponse = new OpenFiberRecipientMigrationService.StatusUpdateMig_Response(response),

                PayloadSerializer = serializer
            };
        }
    }
}