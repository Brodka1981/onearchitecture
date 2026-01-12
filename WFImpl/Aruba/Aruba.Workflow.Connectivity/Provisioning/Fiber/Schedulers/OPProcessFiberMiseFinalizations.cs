using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberMiseFinalizations : OperationBase<DTO.ProcessFiberMiseFinalizationsParameter, ReadModel.ProcessFiberMiseFinalizationsResult, NullWorkflowOperationValidator<DTO.ProcessFiberMiseFinalizationsParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private const string DocumentUploadReminderCode = "MiseDocumentUpload";
        private const string PaymentReminderCode = "MiseFirstOrderPayment";

        private const int DocumentUploadReminderIntervalDays = 2;
        private const int PaymentReminderIntervalDays = 2;

        public OPProcessFiberMiseFinalizations(DTO.ProcessFiberMiseFinalizationsParameter parameter) : base(parameter) { }

        private CUST_ReadModelInterface custReadModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        private NotificationHelper notificationHelper;

        public override void Run()
        {
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            notificationHelper = new NotificationHelper(new CUST_ReadModelInterface(UserContext));

            Result = new ReadModel.ProcessFiberMiseFinalizationsResult
            {
                Details = new List<ReadModel.FiberMiseFinalizationProcessingResult>(),

                ToProcess = 0,
                Processed = 0,
                Failed = 0
            };

            try
            {
                List<ReadModel.FiberServicePendingMiseFinalization> pendingFinalizations = GetPendingFinalizations();

                Result.ToProcess = pendingFinalizations.Count;

                foreach (ReadModel.FiberServicePendingMiseFinalization pendingFinalization in pendingFinalizations)
                {
                    ProcessFinalization(pendingFinalization);
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_PROCESSINGFAILURE, ex);
            }

            if (Result.Failed > 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_PROCESSINGINCOMPLETE);
            }
        }

        private List<ReadModel.FiberServicePendingMiseFinalization> GetPendingFinalizations()
        {
            List<ReadModel.FiberServicePendingMiseFinalization> pendingFinalizations = deliveryReadModelInterface.GetFiberServicePendingMiseFinalizations(DocumentUploadReminderCode, PaymentReminderCode);

            if (Parameter.ServiceId.HasValue || Parameter.CustomerDocumentId.HasValue)
            {
                // process only specific services
                var filteredFinalizations = new List<ReadModel.FiberServicePendingMiseFinalization>();

                if (Parameter.ServiceId.HasValue)
                {
                    filteredFinalizations.AddRange(pendingFinalizations.Where(finalization => finalization.ServiceId == Parameter.ServiceId.Value));
                }

                if (Parameter.CustomerDocumentId.HasValue)
                {
                    filteredFinalizations.AddRange(pendingFinalizations.Where(finalization => finalization.CustomerDocumentId == Parameter.CustomerDocumentId.Value));
                }

                pendingFinalizations = filteredFinalizations;
            }

            return pendingFinalizations;
        }

        private void ProcessFinalization(ReadModel.FiberServicePendingMiseFinalization finalizationInfo)
        {
            FinalizationState? currentState = null;
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            try
            {
                switch (finalizationInfo.MiseStatus)
                {
                    case ReadModel.Enums.CustomerDocumentMISEStatus.WaitingForLastDocuments:
                        currentState = ProcessDocumentCheck(finalizationInfo);
                        break;

                    case ReadModel.Enums.CustomerDocumentMISEStatus.ProcessCompleted:
                        currentState = ProcessCompletion(finalizationInfo);
                        break;

                    default:
                        currentState = FinalizationState.UnexpectedMiseStatus;
                        break;
                }
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = ex.MessageCode;
                processingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_PROVISIONINGPROCESSINGFAILURE;
                processingException = ex;
            }

            var result = new ReadModel.FiberMiseFinalizationProcessingResult
            {
                ServiceId = finalizationInfo.ServiceId,
                OrderId = finalizationInfo.OrderId,

                State = currentState?.ToString() ?? (processingErrorCode != null ? "ERROR" : "UNKNOWN"),
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException)
            };

            if (processingErrorCode == null)
            {
                Result.Details.Add(result);
                Result.Processed++;
            }
            else
            {
                Result.Details.Insert(0, result);
                Result.Failed++;
            }
        }

        private FinalizationState ProcessDocumentCheck(ReadModel.FiberServicePendingMiseFinalization finalizationInfo)
        {
            FinalizationState currentState = FinalizationState.WaitingForDocument;

            bool isDocumentValid = finalizationInfo.DocumentStatus == ReadModel.Enums.CustomerDocumentValidationStatus.Valid;
            bool isDocumentPresent = isDocumentValid || finalizationInfo.DocumentStatus == ReadModel.Enums.CustomerDocumentValidationStatus.Waiting;

            DateTime? reminderDate = finalizationInfo.DocumentUploadReminderLastSentOnUtc?.Date.AddDays(DocumentUploadReminderIntervalDays);
            bool canSendReminder = !reminderDate.HasValue || reminderDate <= DateTime.Today;

            if (!isDocumentPresent && canSendReminder)
            {
                currentState = FinalizationState.DocumentReminder;

                SendDocumentUploadReminder(finalizationInfo);
            }
            else if (isDocumentValid)
            {
                currentState = FinalizationState.WaitingForMiseStatusChange;
            }
            else if (isDocumentPresent)
            {
                currentState = FinalizationState.WaitingForValidation;
            }

            return currentState;
        }

        private FinalizationState ProcessCompletion(ReadModel.FiberServicePendingMiseFinalization finalizationInfo)
        {
            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(finalizationInfo.ServiceId);

            if (service.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.Deactivated)
            {
                MarkMiseProcessFinalized(finalizationInfo.ServiceId, setDocumentActive: false);

                return FinalizationState.ProcessCompleted;
            }

            if (!finalizationInfo.IsDocumentActive)
            {
                MarkMiseDocumentActive(finalizationInfo.ServiceId);
            }

            ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(finalizationInfo.OrderId);

            FinalizationState currentState = FinalizationState.WaitingForPayment;
            DateTime? reminderDate = finalizationInfo.PaymentReminderLastSentOnUtc?.Date.AddDays(PaymentReminderIntervalDays);
            bool canSendReminder = !reminderDate.HasValue || reminderDate <= DateTime.Today;

            if (orderInfo.IsCanceled || orderInfo.IsPaid)
            {
                currentState = FinalizationState.ProcessCompleted;

                MarkMiseProcessFinalized(finalizationInfo.ServiceId);
            }
            else if (!service.ActivatedOnUtc.HasValue)
            {
                currentState = FinalizationState.WaitingForActivationFinalization;
            }
            else if (!orderInfo.IsSddPaymentInProgress && canSendReminder)
            {
                currentState = FinalizationState.PaymentReminder;

                SendPaymentReminder(finalizationInfo, orderInfo, service);
            }
            else if (orderInfo.IsSddPaymentInProgress)
            {
                currentState = FinalizationState.WaitingForSddPayment;
            }

            return currentState;
        }

        private void MarkMiseProcessFinalized(int serviceId, bool setDocumentActive = true)
        {
            try
            {
                deliveryModelInterface.BeginTransaction();

                if (setDocumentActive)
                {
                    deliveryModelInterface.SetCustomerDocumentForServiceActive(serviceId, DTO.Enums.ServiceType.Fiber, true);
                }

                deliveryModelInterface.SetFiberServiceMiseProcessFinalized(serviceId, true);

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
        }

        private void MarkMiseDocumentActive(int serviceId)
        {
            try
            {
                deliveryModelInterface.SetCustomerDocumentForServiceActive(serviceId, DTO.Enums.ServiceType.Fiber, true);
            }
            catch
            {
                // nevermind, we will set this later when marking MISE process as finalized
            }
        }

        private void SendDocumentUploadReminder(ReadModel.FiberServicePendingMiseFinalization finalizationInfo)
        {
            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(finalizationInfo.ServiceId);
            ReadModel.Anagrafica customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);
            ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(finalizationInfo.OrderId.ToString());
            ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(finalizationInfo.OrderId);

            string reminderIterationId = GetReminderIterationId(finalizationInfo.DocumentUploadReminderLastIterationId);

            var notificationData = new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.Sollecito_Verbale_Consegna,
                Parameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription),
                    new NTF.Parameter("CANONE_MENSILE", orderTotal.TotalWithVat),
                    new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                    new NTF.Parameter("COGNOME", customer.CognomeRs),
                    new NTF.Parameter("NOME", customer.Nome),
                    new NTF.Parameter("DATA_SCADENZA_ORDINE", orderInfo.OrderDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                    new NTF.Parameter("IDORDINE", service.OrderID.ToString()),
                    new NTF.Parameter("LOGIN", service.Login),
                    new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString())
                },
                ContextCode = $"{DocumentUploadReminderCode}_{reminderIterationId}",
                SendEmailToCustomer = true,
                SendSmsToCustomer = false,
                SendSmsToContactPerson = false,
                SendOnce = true
            };

            notificationHelper.SendCustomerNotification(service, service.FirstOrderId.Value, notificationData);

            deliveryModelInterface.SetFiberServiceReminderProcessed(finalizationInfo.ServiceId, DocumentUploadReminderCode, DateTime.UtcNow, reminderIterationId, false);
        }

        private void SendPaymentReminder(ReadModel.FiberServicePendingMiseFinalization finalizationInfo, ReadModel.FiberOrderInfo orderInfo, ReadModel.FiberService service)
        {
            ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(orderInfo.OrderId.ToString());
            string reminderIterationId = GetReminderIterationId(finalizationInfo.PaymentReminderLastIterationId);
            ReadModel.Anagrafica customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

            var notificationData = new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.Ricezione_Verbale_MISE,
                Parameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                    new NTF.Parameter("CANONE_MENSILE", orderTotal.TotalWithVat),
                    new NTF.Parameter("COGNOME", customer.CognomeRs),
                    new NTF.Parameter("DATA_SCADENZA_ORDINE", orderInfo.OrderDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                    new NTF.Parameter("IDORDINE", service.OrderID.ToString()),
                    new NTF.Parameter("LOGIN", service.Login),
                    new NTF.Parameter("NOME", customer.Nome),
                    new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                },
                ContextCode = $"{PaymentReminderCode}_{reminderIterationId}",
                SendEmailToCustomer = true,
                SendSmsToCustomer = false,
                SendSmsToContactPerson = false,
                SendOnce = true
            };

            notificationHelper.SendCustomerNotification(service, service.FirstOrderId.Value, notificationData);

            deliveryModelInterface.SetFiberServiceReminderProcessed(finalizationInfo.ServiceId, PaymentReminderCode, DateTime.UtcNow, reminderIterationId, false);
        }

        private static string GetReminderIterationId(string lastIterationId)
        {
            int iterationId;
            if (!string.IsNullOrWhiteSpace(lastIterationId) && int.TryParse(lastIterationId, out iterationId))
            {
                iterationId++;
            }
            else
            {
                iterationId = 0;
            }

            return iterationId.ToString();
        }

        public override void Reverse()
        {
        }

        enum FinalizationState
        {
            UnexpectedMiseStatus,
            WaitingForDocument,
            DocumentReminder,
            WaitingForValidation,
            WaitingForMiseStatusChange,
            WaitingForPayment,
            PaymentReminder,
            WaitingForSddPayment,
            ProcessCompleted,
            WaitingForActivationFinalization
        }
    }
}