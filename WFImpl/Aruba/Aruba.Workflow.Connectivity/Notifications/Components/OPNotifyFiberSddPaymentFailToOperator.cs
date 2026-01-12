using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberSddPaymentFailToOperator : OperationBase<DTO.FiberSddPaymentFailOperatorNotification, ReadModel.FiberSddPaymentFailOperatorNotificationResult, NullWorkflowOperationValidator<DTO.FiberSddPaymentFailOperatorNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberSddPaymentFailToOperator(DTO.FiberSddPaymentFailOperatorNotification parameter) : base(parameter) { }

        private static readonly string Component = ConfigurationManager.AppSettings["Connectivity.JiraNotifications.Component.Billing"] ?? "Billing";

        private readonly JiraNotificationHelper jiraHelper = new JiraNotificationHelper();

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;

        private int serviceId;
        private int orderId;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            serviceId = Parameter.ServiceId;
            orderId = Parameter.OrderId;

            Result = new ReadModel.FiberSddPaymentFailOperatorNotificationResult();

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
                orderInfo = technoServReadModelInterface.GetFiberOrderInfo(orderId);
                reminders = deliveryReadModelInterface.GetFiberServiceReminders(serviceId, "NotifyOperatorFirstOrderSddPaymentFail_Enqueue+5");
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
                JiraIssueData issueData = GetIssueData();
                jiraHelper.CreateIssue(issueData);

                deliveryModelInterface.SetFiberServiceReminderProcessed(serviceId, "NotifyOperatorFirstOrderSddPaymentFail_Enqueue+5", DateTime.UtcNow, GetReminderContext(), false);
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
                    .AppendLine("Un pagamento SDD su un primo ordine Fibra è fallito")
                    .Append("* Codice ordine: ")
                    .AppendLine(orderId.ToString())
                    .AppendLine()
                    .AppendLine("Si prega di effettuare i controlli necessari");

            return new JiraIssueData
            {
                Description = description.ToString(),
                Label = "FALLIMENTO_PAGAMENTO_SDD_PRIMO_ORDINE",
                ExternalReferenceId = serviceId.ToString(),
                Summary = $"{orderId} - Pagamento SDD primo ordine fallito",
                Component = Component
            };
        }

        private string GetReminderContext() => Parameter.SddPaymentId.ToString();

        public override void Reverse()
        {
        }
    }
}