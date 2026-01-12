using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberActivationInProgressReminders : OperationBase<DTO.ProcessFiberActivationInProgressRemindersParameter, ReadModel.ProcessFiberActivationInProgressRemindersResult, NullWorkflowOperationValidator<DTO.ProcessFiberActivationInProgressRemindersParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberActivationInProgressReminders(DTO.ProcessFiberActivationInProgressRemindersParameter parameter) : base(parameter) { }

        private static readonly string[] CoverageWhiteAreas = (ConfigurationManager.AppSettings.Get("Fiber.CoverageWhiteAreas") ?? string.Empty)
            .Split(';')
            .Select(entry => entry.Trim())
            .Where(entry => !string.IsNullOrEmpty(entry))
            .ToArray();

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private NotificationHelper notificationHelper;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            notificationHelper = new NotificationHelper(new CUST_ReadModelInterface(UserContext));
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            Result = new ReadModel.ProcessFiberActivationInProgressRemindersResult
            {
                ToProcess = 0,
                Sent = 0,
                Failed = 0,
                Details = new List<ReadModel.ProcessFiberActivationInProgressRemindersResultDetail>()
            };

            try
            {
                foreach (DTO.ProcessFiberActivationInProgressRemindersReminderConfiguration reminderConfig in Parameter.Reminders)
                {
                    if (string.IsNullOrWhiteSpace(reminderConfig.ReminderCode)) continue;

                    DateTime requestSentBefore = DateTime.Today.Date.AddDays(-reminderConfig.MinDaysAfterRequestSending + 1);
                    DateTime? requestSentAfter = reminderConfig.MaxDaysAfterRequestSending.HasValue ? (DateTime?)DateTime.Today.Date.AddDays(-reminderConfig.MaxDaysAfterRequestSending.Value) : null;

                    List<ReadModel.FiberServiceActivationInProgressReminderToProcess> reminderData = deliveryReadModelInterface.GetFiberServiceActivationInProgressRemindersToProcess(reminderConfig.ReminderCode, requestSentAfter, requestSentBefore, CoverageWhiteAreas);
                    Result.ToProcess += reminderData.Count;

                    foreach (ReadModel.FiberServiceActivationInProgressReminderToProcess serviceReminderData in reminderData)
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

        private void ProcessReminder(DTO.ProcessFiberActivationInProgressRemindersReminderConfiguration config, ReadModel.FiberServiceActivationInProgressReminderToProcess serviceReminderData)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            try
            {
                SendReminder(config, serviceReminderData);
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

            bool isProcessed = processingErrorCode == null;
            if (isProcessed)
            {
                Result.Sent++;
            }
            else
            {
                Result.Failed++;
            }

            Result.Details.Add(new ReadModel.ProcessFiberActivationInProgressRemindersResultDetail
            {
                ServiceId = serviceReminderData.ServiceId,
                OrderId = serviceReminderData.OrderId,
                IsProcessed = isProcessed,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
            });
        }

        private void SendReminder(DTO.ProcessFiberActivationInProgressRemindersReminderConfiguration config, ReadModel.FiberServiceActivationInProgressReminderToProcess serviceReminderData)
        {
            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceReminderData.ServiceId);
            ReadModel.CustomerResult customer = technoCustReadModelInterface.GetCustomers(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, service.LoginID, true).Customers.FirstOrDefault();

            var notificationData = new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.AttivazioneInCorso,
                Parameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription),
                    new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()),
                    new NTF.Parameter("NOME", customer.CustomerFirstName),
                    new NTF.Parameter("COGNOME", customer.CustomerLastName),
                    new NTF.Parameter("LOGIN", service.Login),
                    new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString())
                },
                ContextCode = string.Format($"{config.ReminderCode}-{serviceReminderData.WorkOrderCodeOLO}"),
                SendEmailToCustomer = true,
                SendSmsToCustomer = false,
                SendSmsToContactPerson = true,
                SendOnce = true
            };

            notificationHelper.SendCustomerNotification(service, serviceReminderData.OrderId, notificationData);

            try
            {
                deliveryModelInterface.SetFiberServiceReminderProcessed(serviceReminderData.ServiceId, config.ReminderCode, DateTime.UtcNow, serviceReminderData.WorkOrderCodeOLO);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_REMINDERS_COMMON_PROCESSEDSTATESETFAILURE, ex);
            }
        }

        public override void Reverse()
        {
        }
    }
}