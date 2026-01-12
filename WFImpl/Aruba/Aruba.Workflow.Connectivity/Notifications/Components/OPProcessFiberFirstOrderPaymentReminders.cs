using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberFirstOrderPaymentReminders : OperationBase<DTO.ProcessFiberFirstOrderPaymentRemindersParameter, ReadModel.ProcessFiberFirstOrderPaymentRemindersResult, NullWorkflowOperationValidator<DTO.ProcessFiberFirstOrderPaymentRemindersParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberFirstOrderPaymentReminders(DTO.ProcessFiberFirstOrderPaymentRemindersParameter parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        private NotificationHelper notificationHelper;
        private CUST_ReadModelInterface custReadModelInterface;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            notificationHelper = new NotificationHelper(custReadModelInterface);

            Result = new ReadModel.ProcessFiberFirstOrderPaymentRemindersResult
            {
                ToProcess = 0,
                Sent = 0,
                Skipped = 0,
                Failed = 0,
                Details = new List<ReadModel.ProcessFiberFirstOrderPaymentRemindersResultDetail>()
            };

            try
            {
                foreach (DTO.ProcessFiberFirstOrderPaymentRemindersReminderConfiguration reminderConfig in Parameter.Reminders)
                {
                    if (string.IsNullOrWhiteSpace(reminderConfig.ReminderCode)) continue;

                    DateTime createdBefore = DateTime.Today.AddDays(-reminderConfig.MinDaysAfterCreation + 1);
                    DateTime? createdAfter = reminderConfig.MaxDaysAfterCreation.HasValue ? (DateTime?)DateTime.Today.Date.AddDays(-reminderConfig.MaxDaysAfterCreation.Value) : null;

                    List<ReadModel.FiberServiceFirstOrderPaymentReminderToProcess> reminderData = deliveryReadModelInterface.GetFiberServiceFirstOrderPaymentRemindersToProcess(reminderConfig.ReminderCode, createdAfter, createdBefore);
                    Result.ToProcess += reminderData.Count;

                    foreach (ReadModel.FiberServiceFirstOrderPaymentReminderToProcess serviceReminderData in reminderData)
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

        private void ProcessReminder(DTO.ProcessFiberFirstOrderPaymentRemindersReminderConfiguration config, ReadModel.FiberServiceFirstOrderPaymentReminderToProcess serviceReminderData)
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

                Result.Details.Add(new ReadModel.ProcessFiberFirstOrderPaymentRemindersResultDetail
                {
                    ServiceId = serviceReminderData.ServiceId,
                    OrderId = serviceReminderData.OrderId,
                    IsProcessed = isProcessed,
                    ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException)
                });
            }
            else
            {
                Result.Skipped++;
            }
        }

        private bool SendReminder(DTO.ProcessFiberFirstOrderPaymentRemindersReminderConfiguration config, ReadModel.FiberServiceFirstOrderPaymentReminderToProcess serviceReminderData)
        {
            ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(serviceReminderData.OrderId);
            if (orderInfo.IsCanceled || orderInfo.IsPaid || orderInfo.IsSddPaymentInProgress) return false;

            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceReminderData.ServiceId);
            ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(serviceReminderData.OrderId.ToString());
            var customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

            DateTime orderCreationDate = serviceReminderData.CreatedOnUtc.ToLocalTime();
            DateTime orderCancelationDate = FiberOrderUnpaidExpirationUtility.GetExpirationDate(serviceReminderData.CreatedOnUtc).ToLocalTime();

            var notificationData = new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.SollecitoPag,
                Parameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                    new NTF.Parameter("CANONE_MENSILE", orderTotal.TotalWithVat),
                    new NTF.Parameter("COGNOME", customer.CognomeRs),
                    new NTF.Parameter("DATA_ANNULLAMENTO_ORDINE", orderCancelationDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                    new NTF.Parameter("DATA_EMISSIONE_ORDINE", orderCreationDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                    new NTF.Parameter("DATA_SOSPENSIONE", service.ExpiresOnUtc != null ? service.ExpiresOnUtc.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : null),
                    new NTF.Parameter("IDORDINE", serviceReminderData.OrderId),
                    new NTF.Parameter("IS_MISE", service.IsMise ? "SI" : "NO"),
                    new NTF.Parameter("LOGIN",  service.Login),
                    new NTF.Parameter("MIGRATION_AND_NUMBER_PORTABILITY", service.ActivationType.IsMigration() ? "YES": "NO"),
                    new NTF.Parameter("NOME", customer.Nome),
                    new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription),
                },
                ContextCode = config.ReminderCode,
                SendEmailToCustomer = true,
                SendSmsToCustomer = false,
                SendSmsToContactPerson = false,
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