using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Configuration;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFWManualActivationRequestToOperator : OperationBase<DTO.FWManualActivationRequestOperatorNotification, ReadModel.FWManualActivationRequestOperatorNotificationResult, NullWorkflowOperationValidator<DTO.FWManualActivationRequestOperatorNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFWManualActivationRequestToOperator(DTO.FWManualActivationRequestOperatorNotification parameter) : base(parameter) { }

        private readonly JiraNotificationHelper jiraHelper = new JiraNotificationHelper();

        private CUST_ReadModelInterface custReadModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;

        private DTO.FiberServiceOperation processingOperation;
        private int? processingOperationId;
        private int contextWorkOrderId;
        private int serviceId;

        private bool isProcessingPending;
        private bool isProcessingNeeded;

        private ReadModel.FiberService service;
        private ReadModel.FiberServiceTechnicalInfo serviceTechnicalInfo;
        private ReadModel.Anagrafica customer;

        public override void Run()
        {
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            Result = new ReadModel.FWManualActivationRequestOperatorNotificationResult();

            SetProcessingContext();

            if (isProcessingPending)
            {
                try
                {
                    if (isProcessingNeeded)
                    {
                        SaveEventLogEntry();

                        SendNotification();
                    }
                }
                finally
                {
                    UpdateProcessingOperationStatus();
                }
            }
        }

        private void SetProcessingContext()
        {
            processingOperation = new DTO.FiberServiceOperation
            {
                RequestDateUtc = DateTime.UtcNow,
                RequestNotificationId = $"WorkOrder{Parameter.WorkOrderId}",
                ProcessingSessionId = Parameter.ProcessingSessionId,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingAttempt = 1,
                ProcessingManualExecution = false
            };

            ReadModel.FiberServiceWorkOrder activationWorkOrder;
            ReadModel.FiberServiceOperation existingProcessingOperation;
            try
            {
                activationWorkOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(Parameter.WorkOrderId);

                existingProcessingOperation = deliveryReadModelInterface.GetFiberServiceOperations(null, activationWorkOrder.WorkOrderId, DTO.Enums.FiberServiceEventType.ActivationRequestOperatorNotification).Operations
                    .OrderByDescending(operation => operation.OperationId)
                    .FirstOrDefault(operation => operation.RequestNotificationId == processingOperation.RequestNotificationId);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_PROCESSINGFAILURE, ex);
            }

            if (existingProcessingOperation != null)
            {
                processingOperationId = existingProcessingOperation.OperationId;
                processingOperation.ProcessingAttempt = existingProcessingOperation.ProcessingAttempt + 1;

                Result.IsAlreadyProcessed = existingProcessingOperation.ProcessingSuccess;
                Result.IsAlreadyEnqueued = existingProcessingOperation.ProcessingSessionId != processingOperation.ProcessingSessionId;
            }

            if (activationWorkOrder.Status != FiberServiceWorkOrderStatus.ActivationNotStarted)
            {
                Result.IsActivationAlreadyStarted = true;
                processingOperation.ResponseReasonMessage = "Activation already started";
            }

            contextWorkOrderId = activationWorkOrder.WorkOrderId;
            serviceId = activationWorkOrder.ServiceId.Value;
            isProcessingPending = !Result.IsAlreadyProcessed && !Result.IsAlreadyEnqueued;
            isProcessingNeeded = !Result.IsActivationAlreadyStarted;
        }

        private void SaveEventLogEntry()
        {
            if (processingOperationId.HasValue) return;

            try
            {
                processingOperationId = deliveryModelInterface.AddFiberServiceOperation(contextWorkOrderId, DTO.Enums.FiberServiceEventType.ActivationRequestOperatorNotification, processingOperation);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_PROCESSINGFAILURE, ex);
            }
        }

        private void UpdateProcessingOperationStatus()
        {
            if (!processingOperationId.HasValue) return;

            // if operation was processed with success but there was an error while updating operation status, then we leave WF result as success so that it won't be retried (as there is no need to)
            // the downside is that in Fiber event log operation will be visible as failed, but that's not a big problem in this case
            try
            {
                deliveryModelInterface.UpdateFiberServiceOperation(processingOperationId.Value, processingOperation);
            }
            catch (Exception ex)
            {
                Result.ProcessingDetails = ProcessingErrorUtility.GetDescription(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_PROCESSINGSTATESETFAILURE, ex);
            }
        }

        private void SendNotification()
        {
            try
            {
                service = deliveryReadModelInterface.GetFiberService(serviceId);
                serviceTechnicalInfo = deliveryReadModelInterface.GetFiberServiceTechnicalInfo(serviceId);
                customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

                JiraIssueData issueData = GetIssueData();
                jiraHelper
                    .SetContext(service.FiberServiceOrderCustomerTypeId)
                    .CreateIssue(issueData);

                processingOperation.ProcessingSuccess = true;
            }
            catch (WorkflowOperationException ex)
            {
                processingOperation.ProcessingSuccess = false;
                processingOperation.ProcessingDetails = ProcessingErrorUtility.GetDescription(ex.MessageCode, ex.SystemException);
                throw;
            }
            catch (Exception ex)
            {
                processingOperation.ProcessingSuccess = false;
                processingOperation.ProcessingDetails = ProcessingErrorUtility.GetDescription(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_NOTIFICATIONFAILURE, ex);
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_NOTIFICATIONFAILURE, ex);
            }
        }

        private JiraIssueData GetIssueData()
        {
            var commonProvisioningOrderParameters = OPStartFiberActivation.ProvisioningRequestParameters.Get(service.FiberServiceOrderCustomerTypeId);
            var fwProvisioningOrderParameters = FastwebBulkProvisioning.OPBulkProvisioningExportOrders.ProvisioningOrderParameters.Get(service.FiberServiceOrderCustomerTypeId);

            var description = new StringBuilder()
                .AppendLine("Deve essere eseguita l'attivazione di una nuova linea Fastweb utilizzando il portale.")
                .Append("* ID ordine: ")
                .AppendLine(service.FirstOrderId.ToString())
                .Append("* Tipo di attivazione: ")
                .AppendLine(GetActivationTypeDescription())
                .Append("* Comune: ")
                .AppendLine(service.ActivationCity)
                .Append("* Via: ")
                .AppendLine(service.ActivationAddress)
                .Append("* Numero: ")
                .AppendLine(service.ActivationAddressNumber)
                .Append("* Tecnologia: ")
                .AppendLine(serviceTechnicalInfo.ProviderConnectionTypeCode)
                .Append("* Banda: ")
                .AppendLine(serviceTechnicalInfo.ProviderBandwidthCode)
                .Append("* Interfaccia: ")
                .AppendLine(serviceTechnicalInfo.ProviderDeviceCode ?? serviceTechnicalInfo.ProviderInterfaceCode)
                .Append("* Installazione CPE: ")
                .AppendLine(serviceTechnicalInfo.ProviderDeviceCode != null ? "SI" : "NO")
                .AppendLine("* Durata: 3 mesi")
                .AppendLine($"* Selezionare classe di servizio 1 sotto Vlan Dati Multicos (User Vlan {service.Uvlan})")
                .Append("* Protocollo Cliente: ")
                .AppendLine(service.FirstOrderId.ToString())
                .Append("* KIT di attivazione: ")
                .AppendLine(service.Kit)
                .Append("* SVLAN: ")
                .AppendLine(service.Svlan?.ToString())
                .Append("* CVLAN: ")
                .AppendLine(service.Cvlan?.ToString())
                .Append("* Nuovo cliente finale: ")
                .AppendLine($"{(!string.IsNullOrEmpty(customer?.Nome) ? customer.Nome + " " : string.Empty)}{customer?.CognomeRs ?? string.Empty}")
                .Append("* Referente tecnico OLO: ")
                .AppendLine($"{commonProvisioningOrderParameters.TechnicalContactFirstName} {commonProvisioningOrderParameters.TechnicalContactLastName}, {commonProvisioningOrderParameters.TechnicalContactPhoneNumber}, {commonProvisioningOrderParameters.TechnicalContactEmail}")
                .Append("* Referente cliente finale: ")
                .AppendLine($"{service.ContactFirstName} {service.ContactLastName}, {service.ContactPhoneNumber}, {fwProvisioningOrderParameters.EndCustomerContactEmail}");

            return new JiraIssueData
            {
                Summary = $"{service.FirstOrderId.Value} - Nuova Attivazione dati Fastweb",
                Description = description.ToString(),
                Label = "NUOVA_ATTIVAZIONE_FASTWEB",
                DueDate = DateTime.Today,
                ExternalReferenceId = service.ServiceID.ToString()
            };
        }

        private string GetActivationTypeDescription()
        {
            switch (service.ActivationType)
            {
                case FiberServiceActivationType.NewActivation:
                case FiberServiceActivationType.NonMigrableActivation:
                    return "Delivery";

                case FiberServiceActivationType.Migration:
                    return "Migrazione";

                default:
                    return "-";
            }
        }

        public override void Reverse()
        {
        }
    }
}