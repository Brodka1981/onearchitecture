using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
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
    public class OPProcessFiberDocumentUploadReminders : OperationBase<DTO.ProcessFiberDocumentUploadRemindersParameter, ReadModel.ProcessFiberDocumentUploadRemindersResult, NullWorkflowOperationValidator<DTO.ProcessFiberDocumentUploadRemindersParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberDocumentUploadReminders(DTO.ProcessFiberDocumentUploadRemindersParameter parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        private NotificationHelper notificationHelper;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            notificationHelper = new NotificationHelper(new CUST_ReadModelInterface(UserContext));
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            Result = new ReadModel.ProcessFiberDocumentUploadRemindersResult
            {
                ToProcess = 0,
                Sent = 0,
                Skipped = 0,
                Failed = 0,
                Details = new List<ReadModel.ProcessFiberDocumentUploadRemindersResultDetail>()
            };

            try
            {
                foreach (DTO.ProcessFiberDocumentUploadRemindersReminderConfiguration reminderConfig in Parameter.Reminders)
                {
                    if (string.IsNullOrWhiteSpace(reminderConfig.ReminderCode)) continue;

                    DateTime paidBefore = DateTime.Today.AddDays(-reminderConfig.MinDaysAfterPayment + 1);
                    DateTime? paidAfter = reminderConfig.MaxDaysAfterPayment.HasValue ? (DateTime?)DateTime.Today.Date.AddDays(-reminderConfig.MaxDaysAfterPayment.Value) : null;

                    List<ReadModel.FiberServiceDocumentUploadReminderToProcess> reminderData = deliveryReadModelInterface.GetFiberServiceDocumentUploadRemindersToProcess(reminderConfig.ReminderCode, paidAfter, paidBefore);
                    Result.ToProcess += reminderData.Count;

                    foreach (ReadModel.FiberServiceDocumentUploadReminderToProcess serviceReminderData in reminderData)
                    {
                        ProcessReminder(reminderConfig, serviceReminderData);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_REMINDERS_COMMON_BATCHPROCESSINGFAILURE, ex);
            }

            if (Result.Failed > 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_REMINDERS_COMMON_PROCESSINGINCOMPLETE);
            }
        }

        private void ProcessReminder(DTO.ProcessFiberDocumentUploadRemindersReminderConfiguration config, ReadModel.FiberServiceDocumentUploadReminderToProcess serviceReminderData)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            bool? isReminderSent = null;
            try
            {
                isReminderSent = SendReminder(config, serviceReminderData);
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = ex.MessageCode;
                processingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_REMINDERS_COMMON_REMINDERPROCESSINGFAILURE;
                processingException = ex;
            }

            if (isReminderSent != false)
            {
                bool isProcessed = processingErrorCode == null;
                if (isProcessed)
                {
                    Result.Sent++;
                }
                else
                {
                    Result.Failed++;
                }

                Result.Details.Add(new ReadModel.ProcessFiberDocumentUploadRemindersResultDetail
                {
                    ServiceId = serviceReminderData.ServiceId,
                    OrderId = serviceReminderData.OrderId,
                    IsProcessed = isProcessed,
                    ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
                });
            }
            else
            {
                Result.Skipped++;
            }
        }

        private bool SendReminder(DTO.ProcessFiberDocumentUploadRemindersReminderConfiguration config, ReadModel.FiberServiceDocumentUploadReminderToProcess serviceReminderData)
        {
            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceReminderData.ServiceId);
            ReadModel.CustomerDocumentValidityInfo identityDocumentValidityInfo = null;
            if (service.ServiceCustomerDocumentId.HasValue)
            {
                identityDocumentValidityInfo = deliveryReadModelInterface.GetCustomerDocumentValidityInfo(service.ServiceCustomerDocumentId.Value);
            }

            if (identityDocumentValidityInfo?.IsValid == true) return false; // in the meantime customer has uploaded a valid document, so no need to send reminder

            DateTime orderCancelationDate = serviceReminderData.ActivationOrderConfirmedOnUtc.ToLocalTime().AddMonths(3);

            ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(serviceReminderData.OrderId);
            bool isAlreadyPaid = orderInfo.IsPaid || orderInfo.IsSddPaymentInProgress;

            ReadModel.CustomerResult customer = technoCustReadModelInterface.GetCustomers(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, service.LoginID, true).Customers.FirstOrDefault();

            var notificationData = new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.Richiesta_Documento,
                Parameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                    new NTF.Parameter("COGNOME", customer.CustomerLastName),
                    new NTF.Parameter("IS_MISE", service.IsMise ? "SI" : "NO"),
                    new NTF.Parameter("DATA_ANNULLAMENTO_ORDINE", orderCancelationDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                    new NTF.Parameter("LOGIN", service.Login),
                    new NTF.Parameter("NOME", customer.CustomerFirstName),
                    new NTF.Parameter("PAGAMENTO", isAlreadyPaid ? "OK" : ""),
                    new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                },
                ContextCode = config.ReminderCode,
                SendEmailToCustomer = true,
                SendSmsToCustomer = false,
                SendSmsToContactPerson = true,
                SendOnce = true
            };

            notificationHelper.SendCustomerNotification(service, serviceReminderData.OrderId, notificationData);

            try
            {
                deliveryModelInterface.SetFiberServiceReminderProcessed(serviceReminderData.ServiceId, config.ReminderCode, DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_REMINDERS_COMMON_PROCESSEDSTATESETFAILURE, ex);
            }

            return true;
        }

        public override void Reverse()
        {
        }
    }
}