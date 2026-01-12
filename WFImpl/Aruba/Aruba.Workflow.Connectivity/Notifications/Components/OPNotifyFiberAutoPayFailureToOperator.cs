using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberAutoPayFailureToOperator : OperationBase<DTO.FiberAutoPayFailureOperatorNotification, ReadModel.FiberAutoPayFailureOperatorNotificationResult, NullWorkflowOperationValidator<DTO.FiberAutoPayFailureOperatorNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberAutoPayFailureToOperator(DTO.FiberAutoPayFailureOperatorNotification parameter) : base(parameter) { }

        private readonly JiraNotificationHelper jiraHelper = new JiraNotificationHelper();

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;

        private int serviceId;
        private ReadModel.FiberService service;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            serviceId = Parameter.ServiceId;

            Result = new ReadModel.FiberAutoPayFailureOperatorNotificationResult();

            SetProcessingContext();

            if (!Result.IsAlreadyProcessed && !Result.IsAlreadyPaid)
            {
                SendNotification();
            }
        }

        private void SetProcessingContext()
        {
            ReadModel.FiberOrderInfo orderInfo;
            List<ReadModel.FiberServiceReminder> reminders;

            try
            {
                orderInfo = technoServReadModelInterface.GetFiberOrderInfo(Parameter.OrderId);
                reminders = deliveryReadModelInterface.GetFiberServiceReminders(serviceId, "NotifyOperatorAutoPayFailure_Expiration+1");
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_PROCESSINGFAILURE, ex);
            }

            Result.IsAlreadyPaid = orderInfo.IsPaid || orderInfo.IsSddPaymentInProgress;
            Result.IsAlreadyProcessed = reminders.Any(reminder => reminder.ReminderContext == GetReminderContext() && reminder.ProcessedOnUtc.HasValue);
        }

        private void SendNotification()
        {
            try
            {
                service = deliveryReadModelInterface.GetFiberService(serviceId);

                JiraIssueData issueData = GetIssueData();
                jiraHelper.CreateIssue(issueData);

                deliveryModelInterface.SetFiberServiceReminderProcessed(serviceId, "NotifyOperatorAutoPayFailure_Expiration+1", DateTime.UtcNow, GetReminderContext(), false);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_NOTIFICATIONFAILURE, ex);
            }
        }

        private JiraIssueData GetIssueData()
        {
            var description = new StringBuilder()
                    .AppendLine("Non è stato possibile effettuare il prelievo automatico per il seguente ordine")
                    .Append("* Codice ordine: ")
                    .AppendLine(Parameter.OrderId.ToString());

            return new JiraIssueData
            {
                Summary = $"{Parameter.OrderId} - Segnalazione prelievo automatico fallito",
                Description = description.ToString(),
                Label = "PROBLEMA_PRELIEVO_AUTOMATICO",
                ExternalReferenceId = service.ServiceID.ToString()
            };
        }

        private string GetReminderContext() => Parameter.ExpirationDate.ToString("yyyy-MM-dd");

        public override void Reverse()
        {
        }
    }
}