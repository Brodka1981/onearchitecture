using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Activation.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Configuration;
using System.Text;
using Aruba.Workflow.Connectivity.EmptyIntervention.Operations;
using DTO = Aruba.Business.DTO;
using OpenFiberRecipientMigrationService = Aruba.ServiceReferences.OpenFiberRecipientMigrationService;
using OpenFiberRescheduleService = Aruba.ServiceReferences.OpenFiberRescheduleService;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPChangeFiberActivationAppointmentDate : OperationBase<DTO.ChangeFiberActivationAppointmentDateRequest, ReadModel.FiberProvisioningOperationResult, NullWorkflowOperationValidator<DTO.ChangeFiberActivationAppointmentDateRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPChangeFiberActivationAppointmentDate(DTO.ChangeFiberActivationAppointmentDateRequest parameter) : base(parameter) { }

        private static readonly string RequestReasonCode = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Activation.Reschedule.OFReasonCode") ?? "D13";
        private static readonly string RequestReasonMessage = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Activation.Reschedule.OFReasonMessage") ?? "D13";
        private static readonly string OperationServiceNote = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Activation.Reschedule.NoteContent") ?? "WFChangeFiberActivationAppointmentDate";

        private static readonly ReadModel.Enums.FiberServiceWorkOrderStatus[] AllowedWorkOrderStatuses = {
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcquired,
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAccepted
        };

        private readonly JiraNotificationHelper jiraHelper = new JiraNotificationHelper();

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private ActivationOperationHelper activationOperationHelper;
        private ServiceOperationHelper serviceOperationHelper;
        private ServiceProvisioningLock provisioningLock;

        private DateTime processingDateUtc;
        private bool isMigration;
        private int serviceId;
        private DateTime newActivationAppointmentDate;
        private DTO.ChangeFiberActivationAppointmentDateRequestContactData newContactData;
        private ReadModel.FiberService service;
        private ReadModel.FiberServiceWorkOrder workOrder;
        private ProvisioningOperation provisioningOperation;
        private int? serviceOperationId;

        private bool requestContactFromOperator = false;
        private bool requestOpenFiberEmptyIntervention = false;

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

                SaveAdditionalData();

                provisioningOperation = requestContactFromOperator ? SendContactRequestToOperator() : SendProvisioningRequest(CreateProvisioningRequest());
                Result = provisioningOperation.ToResult();

                ProcessProvisioningResult();

                provisioningOperation.EnsureSuccess();
                provisioningLock.Release();

                NotifyCustomer();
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
            requestContactFromOperator = service.Provider != ReadModel.Enums.FiberServiceProvider.OpenFiber;

            newContactData = Parameter.NewContactData;

            if (isMigration)
            {
                newActivationAppointmentDate = Parameter.NewActivationAppointmentDate.Value;
            }
            else if (Parameter.IsCustomerRequest)
            {
                newActivationAppointmentDate = service.ActivationAppointmentDate.Date.AddWorkDays(3);
            }
            else
            {
                newActivationAppointmentDate = Parameter.NewActivationAppointmentDate.Value.Date;
            }

            if (Parameter.IsCustomerRequest)
            {
                if (service.ActivationAppointmentStatus == ReadModel.Enums.FiberServiceActivationAppointmentStatus.DeliveryNotConfirmed
                    || service.ActivationAppointmentStatus == ReadModel.Enums.FiberServiceActivationAppointmentStatus.MigrationNotConfirmed)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_APPOINTMENTDAYCONFIRMATIONPENDING);
                }

                bool isActivationWithRouter = service.RouterOFDeviceType != null;
                bool isMigrationConfirmed = service.ActivationAppointmentStatus == ReadModel.Enums.FiberServiceActivationAppointmentStatus.MigrationConfirmed
                    || service.ActivationAppointmentStatus == ReadModel.Enums.FiberServiceActivationAppointmentStatus.MigrationAutoConfirmed;

                if (isMigrationConfirmed && !isActivationWithRouter)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_APPOINTMENTDATECHANGENOTALLOWED);
                }

                if (service.ActivationAppointmentDate.Date <= DateTime.Today)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_OPERATIONTIMEFRAMEEXCEEDED);
                }
            }

            DateTime iavThresholdDate = service.ActivationAppointmentDate.Date.AddWorkDays(-1).AddHours(14);
            if (DateTime.Now >= iavThresholdDate)
            {
                requestOpenFiberEmptyIntervention = service.Provider == ReadModel.Enums.FiberServiceProvider.OpenFiber
                    && workOrder.Status != ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcquireSuspended
                    && workOrder.Status != ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptSuspended
                    && workOrder.Status != ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCancelStarted;
            }
            
            if (!isMigration)
            {
                DateTime changeThresholdDate = service.ActivationAppointmentDate.Date.AddWorkDays(-1).AddHours(14);
                if (DateTime.Now >= changeThresholdDate)
                {
                    if (Parameter.IsCustomerRequest)
                    {
                        // this is extra paid operation
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_OPERATIONTIMEFRAMEEXCEEDED);
                    }
                }
            }

            if (isMigration && Parameter.IsCustomerRequest)
            {
                DateTime changeThresholdDate = service.ActivationAppointmentDate.Date.AddWorkDays(-1).AddHours(18);
                if (DateTime.Now >= changeThresholdDate)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_OPERATIONTIMEFRAMEEXCEEDED);
                }
            }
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
            try
            {
                deliveryModelInterface.SetFiberServiceActivationAppointmentDate(serviceId, newActivationAppointmentDate, ActivationAppointmentDateUtility.GetInitialStatus(isMigration));
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }

            if (requestOpenFiberEmptyIntervention)
            {
                try
                {
                    deliveryModelInterface.BeginTransaction();

                    var pinId = deliveryModelInterface.FiberServiceEmptyInterventionInsertPin(workOrder.WorkOrderId, null,
                        IavHelper.RescheduleAfter14Reason, DTO.Enums.FiberServiceEmptyInterventionPinStatuses.Valid, service.ActivationAppointmentDate.ToUniversalTime(),
                        Parameter.IsCustomerRequest ? IavHelper.SystemUser : Parameter.Operator);

                    deliveryModelInterface.FiberServiceEmptyInterventionUpdateOperation(pinId, serviceOperationId.Value);

                    deliveryModelInterface.CommitTransaction();
                }
                catch (Exception ex)
                {
                    deliveryModelInterface.RollbackTransaction();

                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_EMPTYINTERVENTION_SAVEFAILURE, ex);
                }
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
                    var migSerializer = SoapPayloadSerializer.ForOperation(typeof(OpenFiberRecipientMigrationService.RecipientMigrationService), "Rec_RescheduleMig");
                    var migRequest = (OpenFiberRecipientMigrationService.Rec_RescheduleMig_Req_Type)request;
                    var migResponse = activationOperationHelper.SendProvisioningRequest(serviceManager => serviceManager.GetOpenFiberRecipientMigrationService().Rec_RescheduleMig(migRequest));
                    return ProvisioningOperation.Create(migRequest, migResponse, migSerializer);

                default:
                    var stdSerializer = SoapPayloadSerializer.ForOperation(typeof(OpenFiberRescheduleService.OLO_Reschedule), "OLO_Reschedule");
                    var stdRequest = (OpenFiberRescheduleService.OLO_Reschedule_Req)request;
                    var stdResponse = activationOperationHelper.SendProvisioningRequest(serviceManager => serviceManager.GetOpenFiberRescheduleService().OLO_Reschedule(stdRequest));
                    return ProvisioningOperation.Create(stdRequest, stdResponse, stdSerializer);
            }
        }

        private object CreateProvisioningRequest()
        {
            switch (service.ActivationType)
            {
                case ReadModel.Enums.FiberServiceActivationType.Migration:
                    var migRequest = new OpenFiberRecipientMigrationService.Rec_RescheduleMig_Req_Type
                    {
                        CODICE_OPERATORE_REC = OpenFiberProvisioningConstants.OperatorCode,
                        CODICE_OPERATORE_WHS = OpenFiberProvisioningConstants.WholesaleOperatorCode,
                        CODICE_ORDINE_REC = workOrder.OrderCodeOLO,
                        DATA_NOTIFICA = processingDateUtc.ToLocalTime(),
                        ID_NOTIFICA = GetNextNotificationId(),
                        DATA_PREVISTA_ATTIVAZIONE = newActivationAppointmentDate.Date,
                        ORARIO_APPUNTAMENTOValue = newActivationAppointmentDate.TimeOfDay,
                        CODICE_MOTIVAZIONE = RequestReasonCode,
                        MOTIVAZIONE = RequestReasonMessage
                    };
                    if (newContactData != null)
                    {
                        migRequest.NOME_CLIENTE = newContactData.FirstName;
                        migRequest.COGNOME_CLIENTE = newContactData.LastName;
                        migRequest.RECAPITO_TELEFONICO_CLIENTE_1 = OpenFiberRequestHelper.TrimPhoneNumber(newContactData.PhoneNumber);
                    }
                    return migRequest;

                default:
                    var stdRequest = new OpenFiberRescheduleService.OLO_Reschedule_Req
                    {
                        CODICE_OPERATORE = OpenFiberProvisioningConstants.OperatorCode,
                        CODICE_ORDINE_OLO = workOrder.OrderCodeOLO,
                        DATA_NOTIFICA = processingDateUtc.ToLocalTime(),
                        ID_NOTIFICA = GetNextNotificationId(),
                        DATA_PREVISTA_ATTIVAZIONE = newActivationAppointmentDate.Date,
                        CODICE_MOTIVAZIONE = RequestReasonCode,
                        MOTIVAZIONE = RequestReasonMessage
                    };
                    if (newContactData != null)
                    {
                        stdRequest.NOME_CLIENTE = newContactData.FirstName;
                        stdRequest.COGNOME_CLIENTE = newContactData.LastName;
                        stdRequest.RECAPITO_TELEFONICO_CLIENTE_1 = OpenFiberRequestHelper.TrimPhoneNumber(newContactData.PhoneNumber);
                    }
                    return stdRequest;
            }
        }

        private ProvisioningOperation SendContactRequestToOperator()
        {
            JiraIssueData issueData = GetIssueData();
            jiraHelper
                .SetContext(service.FiberServiceOrderCustomerTypeId)
                .CreateIssue(issueData);

            return ProvisioningOperation.EmptySuccess();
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
            ? (requestContactFromOperator ? DTO.Enums.FiberServiceEventType.DacModificationRequestOperatorNotification : DTO.Enums.FiberServiceEventType.DacModificationRequestSent)
            : DTO.Enums.FiberServiceEventType.DacModificationRequestFailed;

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
            int requestNumber = deliveryReadModelInterface.GetFiberServiceOperations(null, workOrder.WorkOrderId, DTO.Enums.FiberServiceEventType.DacModificationRequestSent, null).Count + 1;
            return $"{workOrder.OrderCodeOLO}_RESCHEDULEDAC_{requestNumber}";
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

        private void NotifyCustomer()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberGenericEventToCustomer", new DTO.FiberGenericEventCustomerNotification
            {
                EventType = DTO.Enums.FiberServiceEventType.DacModificationRequestSent,
                EventId = Guid.NewGuid().ToString(),
                ServiceId = serviceId,
                OrderId = workOrder.OrderId,
                ActivationAppointmentDate = newActivationAppointmentDate
            });

            if (newContactData != null && newContactData.PhoneNumber != service.ContactPhoneNumber.ToString())
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberContactDataChangeToCustomer", new DTO.FiberContactDataChangeCustomerNotification
                {
                    ServiceId = serviceId
                });
            }
        }

        private JiraIssueData GetIssueData()
        {
            var description = new StringBuilder()
                .AppendLine("Richiesta contatto per modifica appuntamento:")
                .Append("* ID ordine: ")
                .AppendLine(workOrder.OrderId?.ToString())
                .AppendLine()
                .AppendLine("Referente cliente finale:");

            if (newContactData != null)
            {
                description = description
                    .AppendLine($"* {newContactData.FirstName}")
                    .AppendLine($"* {newContactData.LastName}")
                    .AppendLine($"* {newContactData.PhoneNumber}");
            }
            else
            {
                description = description
                    .AppendLine($"* {service.ContactFirstName}")
                    .AppendLine($"* {service.ContactLastName}")
                    .AppendLine($"* {service.ContactPhoneNumber}");
            }

            return new JiraIssueData
            {
                Summary = $"{workOrder.OrderId} - Richiesta Modifica DAC Cliente",
                Description = description.ToString(),
                Label = "RDAC_FASTWEB",
                DueDate = DateTime.Today,
                ExternalReferenceId = service.ServiceID.ToString()
            };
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

            public static ProvisioningOperation Create(OpenFiberRescheduleService.OLO_Reschedule_Req request, OpenFiberRescheduleService.Response response, SoapPayloadSerializer serializer) => new ProvisioningOperation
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

                WrappedRequest = new OpenFiberRescheduleService.OLO_RescheduleRequest(request),
                WrappedResponse = new OpenFiberRescheduleService.OLO_RescheduleResponse(response),

                PayloadSerializer = serializer
            };

            public static ProvisioningOperation Create(OpenFiberRecipientMigrationService.Rec_RescheduleMig_Req_Type request, OpenFiberRecipientMigrationService.Rec_Response_Type response, SoapPayloadSerializer serializer) => new ProvisioningOperation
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

                WrappedRequest = new OpenFiberRecipientMigrationService.RescheduleMig_Request(request),
                WrappedResponse = new OpenFiberRecipientMigrationService.RescheduleMig_Response(response),

                PayloadSerializer = serializer
            };

            public static ProvisioningOperation EmptySuccess() => new ProvisioningOperation
            {
                Response = new ProvisioningResponse
                {
                    ESITO = true
                }
            };
        }
    }
}