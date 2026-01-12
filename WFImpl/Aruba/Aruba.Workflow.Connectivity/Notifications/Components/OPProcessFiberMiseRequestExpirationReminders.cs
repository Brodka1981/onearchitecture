using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberMiseRequestExpirationReminders : OperationBase<DTO.ProcessFiberMiseRequestExpirationRemindersParameter, ReadModel.ProcessFiberMiseRequestExpirationRemindersResult, NullWorkflowOperationValidator<DTO.ProcessFiberMiseRequestExpirationRemindersParameter>>
    {
        private static readonly DateTime? MockedProcessingDate = ConfigurationManager.AppSettings.Get("Fiber.Notifications.MiseRequestExpirationReminder.MockedProcessingDate").ToDateTimeNull();

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberMiseRequestExpirationReminders(DTO.ProcessFiberMiseRequestExpirationRemindersParameter parameter) : base(parameter) { }

        private readonly JiraNotificationHelper jiraHelper = new JiraNotificationHelper();

        private DELIVERY_ModelInterface deliveryModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;

        private DateTime processingDateUtc;

        public override void Run()
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            processingDateUtc = MockedProcessingDate ?? DateTime.UtcNow;

            Result = new ReadModel.ProcessFiberMiseRequestExpirationRemindersResult
            {
                ToProcess = 0,
                Created = 0,
                Canceled = 0,
                Processed = 0,
                Failed = 0,
                Details = new List<ReadModel.ProcessFiberMiseRequestExpirationRemindersResultDetail>()
            };

            DateTime reminderDate = processingDateUtc.ToLocalTime().Date;
            try
            {
                foreach (DTO.ProcessFiberMiseRequestExpirationRemindersReminderConfiguration reminderConfig in Parameter.Reminders)
                {
                    if (string.IsNullOrWhiteSpace(reminderConfig.ReminderCode)) continue;

                    DateTime requestedFromDate = reminderDate.AddDays(-reminderConfig.MaxDaysFromVoucherRequest);
                    DateTime requestedToDate = reminderDate.AddDays(-reminderConfig.MinDaysFromVoucherRequest);

                    List<ReadModel.FiberServiceMiseRequestExpirationReminderToProcess> reminderData = deliveryReadModelInterface.GetFiberServiceMiseRequestExpirationRemindersToProcess(reminderConfig.ReminderCode, requestedFromDate, requestedToDate);
                    Result.ToProcess += reminderData.Count;

                    foreach (ReadModel.FiberServiceMiseRequestExpirationReminderToProcess serviceReminderData in reminderData)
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

        private void ProcessReminder(DTO.ProcessFiberMiseRequestExpirationRemindersReminderConfiguration config, ReadModel.FiberServiceMiseRequestExpirationReminderToProcess serviceReminderData)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            ProcessingState? processingState = null;
            try
            {
                ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(serviceReminderData.OrderId);
                if (!orderInfo.IsCanceled)
                {
                    processingState = SendReminder(config.ReminderCode, serviceReminderData);
                }
                else
                {
                    processingState = AbortReminder(config.ReminderCode, serviceReminderData);
                }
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

            switch (processingState)
            {
                case ProcessingState.Created:
                    Result.Created++;
                    Result.Processed++;

                    break;

                case ProcessingState.Canceled:
                    Result.Canceled++;
                    Result.Processed++;

                    break;

                case null:
                    Result.Failed++;

                    break;
            }

            Result.Details.Add(new ReadModel.ProcessFiberMiseRequestExpirationRemindersResultDetail
            {
                ServiceId = serviceReminderData.ServiceId,
                OrderId = serviceReminderData.OrderId,

                State = processingState?.ToString() ?? (processingErrorCode != null ? "ERROR" : "UNKNOWN"),
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
            });
        }

        private ProcessingState SendReminder(string reminderCode, ReadModel.FiberServiceMiseRequestExpirationReminderToProcess serviceReminderData)
        {
            ReadModel.FiberServiceMiseVoucherInfo voucherInfo = deliveryReadModelInterface.GetFiberServiceMiseVoucherInfo(serviceReminderData.ServiceId);
            string reminderContext = voucherInfo.RequestDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            JiraIssueData issueData = GetIssueData(serviceReminderData, voucherInfo);
            jiraHelper.CreateIssue(issueData);

            deliveryModelInterface.SetFiberServiceReminderProcessed(serviceReminderData.ServiceId, reminderCode, processingDateUtc, reminderContext, matchReminderContext: false);

            return ProcessingState.Created;
        }

        private ProcessingState AbortReminder(string reminderCode, ReadModel.FiberServiceMiseRequestExpirationReminderToProcess serviceReminderData)
        {
            ReadModel.FiberServiceReminder currentReminderInfo = deliveryReadModelInterface.GetFiberServiceReminders(serviceReminderData.ServiceId, reminderCode).SingleOrDefault();

            deliveryModelInterface.SetFiberServiceReminderProcessed(serviceReminderData.ServiceId, reminderCode, currentReminderInfo?.ProcessedOnUtc, currentReminderInfo?.ReminderContext, matchReminderContext: false, isProcessingAborted: true);

            return ProcessingState.Canceled;
        }

        private JiraIssueData GetIssueData(ReadModel.FiberServiceMiseRequestExpirationReminderToProcess serviceReminderData, ReadModel.FiberServiceMiseVoucherInfo voucherInfo)
        {
            var description = new StringBuilder()
                .AppendLine("Si richiede la verifica di un voucher in scadenza:")
                .Append("* codice ordine: ")
                .AppendLine(serviceReminderData.OrderId.ToString())
                .Append("* data della richiesta attivazione: ")
                .AppendLine(voucherInfo.RequestDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture))
                .AppendLine();

            return new JiraIssueData
            {
                Summary = $"{serviceReminderData.OrderId} - Gestione voucher in scadenza",
                Description = description.ToString(),
                Label = "FIBRA_VOUCHER_IN_SCADENZA",
                ExternalReferenceId = serviceReminderData.ServiceId.ToString()
            };
        }

        public override void Reverse()
        {
        }

        enum ProcessingState
        {
            Created,
            Canceled
        }
    }
}