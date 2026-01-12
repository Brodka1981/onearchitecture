using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Globalization;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberUnpaidRenewToOperator : OperationBase<DTO.FiberUnpaidRenewOperatorNotification, ReadModel.FiberUnpaidRenewOperatorNotificationResult, NullWorkflowOperationValidator<DTO.FiberUnpaidRenewOperatorNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberUnpaidRenewToOperator(DTO.FiberUnpaidRenewOperatorNotification parameter) : base(parameter) { }

        private readonly JiraNotificationHelper jiraHelper = new JiraNotificationHelper();

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;

        private DTO.FiberServiceOperation processingOperation;
        private int? processingOperationId;
        private int contextWorkOrderId;

        private bool isProcessingPending;
        private bool isProcessingNeeded;

        private ReadModel.FiberService service;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            Result = new ReadModel.FiberUnpaidRenewOperatorNotificationResult();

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
                RequestNotificationId = $"Order{Parameter.OrderId}",
                ProcessingSessionId = Parameter.ProcessingSessionId,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingAttempt = 1,
                ProcessingManualExecution = false
            };

            ReadModel.FiberServiceWorkOrder activationWorkOrder;
            ReadModel.FiberServiceOperation existingProcessingOperation;
            ReadModel.FiberOrderInfo orderInfo;
            try
            {
                orderInfo = technoServReadModelInterface.GetFiberOrderInfo(Parameter.OrderId);

                activationWorkOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(Parameter.ServiceId, DTO.Enums.FiberServiceWorkOrderType.Activation);

                existingProcessingOperation = deliveryReadModelInterface.GetFiberServiceOperations(null, activationWorkOrder.WorkOrderId, DTO.Enums.FiberServiceEventType.LineRenewNotPaidOperatorNotification).Operations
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

            if (orderInfo.IsPaid || orderInfo.IsSddPaymentInProgress)
            {
                Result.IsAlreadyPaid = true;
                processingOperation.ResponseReasonMessage = "Order already paid";
            }

            contextWorkOrderId = activationWorkOrder.WorkOrderId;
            isProcessingPending = !Result.IsAlreadyProcessed && !Result.IsAlreadyEnqueued;
            isProcessingNeeded = !Result.IsAlreadyPaid;
        }

        private void SaveEventLogEntry()
        {
            if (processingOperationId.HasValue) return;

            try
            {
                processingOperationId = deliveryModelInterface.AddFiberServiceOperation(contextWorkOrderId, DTO.Enums.FiberServiceEventType.LineRenewNotPaidOperatorNotification, processingOperation);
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
                service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);

                JiraIssueData issueData = GetIssueData();
                jiraHelper.CreateIssue(issueData);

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
            ReadModel.CustomerResult customer = technoCustReadModelInterface.GetCustomerByID(service.CustomerID);
            ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(Parameter.OrderId.ToString());

            string cognomeRs = !string.IsNullOrWhiteSpace(customer.CustomerBusinessName) && customer.CustomerBusinessName != customer.CustomerLastName
                ? $"Rag. Soc.: {customer.CustomerBusinessName}"
                : $"Cognome: { customer.CustomerLastName}";

            var itCulture = new CultureInfo("it-IT");

            var description = new StringBuilder()
                .AppendLine("Inviare raccomandata di sollecito pagamento")
                .Append("* Codice ordine: ")
                .AppendLine(Parameter.OrderId.ToString())
                .Append("* Importo ordine: ")
                .AppendLine($"{orderTotal.TotalWithVat.ToString(itCulture)} {itCulture.NumberFormat.CurrencySymbol}")
                .Append("* Nome: ")
                .AppendLine(customer.CustomerFirstName)
                .Append("* ")
                .AppendLine(cognomeRs)
                .Append("* Indirizzo: ")
                .AppendLine(customer.Address)
                .Append("* Comune: ")
                .AppendLine(customer.Commune)
                .Append("* CAP: ")
                .AppendLine(customer.ZipCode)
                .Append("* Provincia: ")
                .AppendLine(customer.ProvinceCode);

            return new JiraIssueData
            {
                Summary = $"{Parameter.OrderId} - Inviare raccomandata di sollecito pagamento",
                Description = description.ToString(),
                Label = "SOLLECITO_PAGAMENTO_INVIO_RACCOMANDATA",
                ExternalReferenceId = service.ServiceID.ToString()
            };
        }

        public override void Reverse()
        {
        }
    }
}