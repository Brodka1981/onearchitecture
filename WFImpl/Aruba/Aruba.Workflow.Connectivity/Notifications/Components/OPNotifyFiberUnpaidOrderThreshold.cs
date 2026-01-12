using Aruba.Business.ReadModel;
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

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberUnpaidOrderThreshold : OperationBase<DTO.FiberUnpaidOrderThresholdParameter, ProcessFiberUnpaidOrdersThresholdResult, NullWorkflowOperationValidator<DTO.FiberUnpaidOrderThresholdParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPNotifyFiberUnpaidOrderThreshold(DTO.FiberUnpaidOrderThresholdParameter parameter) : base(parameter) { }

        private static readonly int unpaidOrderThreshold = ConfigurationManager.AppSettings["Fiber.Notifications.UnpaidOrderThreshold.MinUnpaidOrders"].ToInt(3);
        private static readonly int unpaidOrderThresholdMinDaysToOpenJiraTask = ConfigurationManager.AppSettings["Fiber.Notifications.UnpaidOrderThreshold.MinDaysToOpenJiraTask"].ToInt(15);

        private static readonly string JiraComponent = ConfigurationManager.AppSettings["Connectivity.JiraNotifications.Component.Billing"] ?? "Billing";

        private const string reminderCode = "FiberUnpaidOrderThreshold";

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private JiraNotificationHelper jiraIssueHelper;

        public override void Run()
        {
            try
            {
                technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
                jiraIssueHelper = new JiraNotificationHelper();

                var processingResults = new List<ProcessFiberUnpaidOrdersThresholdDetail>();
                Result = new ProcessFiberUnpaidOrdersThresholdResult() { Results = processingResults };

                var alertsToSend = GetAlertsToSend();

                foreach (var alert in alertsToSend)
                {
                    Result.Results.Add(Process(alert));
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERUNPAIDORDERSTHRESHOLD_PROCESSINGFAILURE, ex);
            }

            if (Result.Results.Any(result => !result.IsProcessed))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERUNPAIDORDERSTHRESHOLD_PROCESSINGINCOMPLETE);
            }
        }

        private List<AlertDetails> GetAlertsToSend()
        {
            var alertsToSend = new List<AlertDetails>();

            var candidateServices = deliveryReadModelInterface.GetFiberServiceUnpaidOrdersThresholdCandidates(reminderCode);
            var customerIds = string.Join(",", candidateServices.Select(service => service.CustomerID).Distinct());

            //get all fibers service not paid
            FiberOrderBasicInfoResult activationOrdersSearchResult = technoServReadModelInterface.GetFiberOrders(
                orderType: DTO.Enums.FiberServiceOrderType.FirstPurchase,
                isPaid: false,
                isCanceled: false,
                isPaymentInProgress: false,
                isDelivered: true,
                customerIds: customerIds
            );

            FiberOrderBasicInfoResult renewOrdersSearchResult = technoServReadModelInterface.GetFiberOrders(
                orderType: DTO.Enums.FiberServiceOrderType.Renew,
                isPaid: false,
                isCanceled: false,
                isPaymentInProgress: false,
                customerIds: customerIds
            );

            var allUnpaidOrders = activationOrdersSearchResult.Orders.Concat(renewOrdersSearchResult.Orders);

            var candidates = candidateServices.GroupBy(c => c.CustomerID);

            foreach (var customer in candidates)
            {
                var serviceIds = customer.Select(c => c.ServiceId);
                var unpaidOrders = allUnpaidOrders.Where(o => serviceIds.Contains(o.ServiceId)); //IDCollegamento

                DateTime? lastAlertDate = customer.First().LastAlertDate;
                var canSendAlert = unpaidOrders.Count() >= unpaidOrderThreshold && (lastAlertDate == null || (DateTime.Today - lastAlertDate.Value.Date).TotalDays >= unpaidOrderThresholdMinDaysToOpenJiraTask);

                if (canSendAlert)
                {
                    alertsToSend.Add(new AlertDetails
                    {
                        Logins = customer.Select(c => c.Login).Distinct().ToList(),
                        ServiceIds = unpaidOrders.Select(o => o.ServiceId).Distinct().ToList(),
                        OrderIds = unpaidOrders.Select(o => o.OrderId).ToList()
                    });
                }
            }

            return alertsToSend;
        }

        private ProcessFiberUnpaidOrdersThresholdDetail Process(AlertDetails alert)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            try
            {
                CreateJiraIssue(alert);

                foreach (var serviceId in alert.ServiceIds)
                {
                    deliveryModelInterface.SetFiberServiceReminderProcessed(serviceId, reminderCode, DateTime.Today);
                }
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = ex.MessageCode;
                processingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERUNPAIDORDERSTHRESHOLD;
                processingException = ex;
            }

            return new ProcessFiberUnpaidOrdersThresholdDetail
            {
                Login = string.Join(",", alert.Logins),
                IsProcessed = processingErrorCode == null,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException)
            };
        }

        private void CreateJiraIssue(AlertDetails alertDetails)
        {
            var partialSummary = alertDetails.Logins.Count > 1 ? $" (e altri {alertDetails.Logins.Count - 1}) " : string.Empty;

            var body = new JiraIssueData
            {
                Description = GetJiraIssueDescription(alertDetails.Logins, alertDetails.OrderIds.Count),
                Label = "FIBRA_RAGGIUNTA_QUOTA_ORDINI_NON_PAGATI",
                ExternalReferenceId = "Provisioning Connettività",
                Summary = $"{alertDetails.Logins.First()}{partialSummary}- Raggiunta quota ordini non pagati",
                Component = JiraComponent
            };

            jiraIssueHelper.CreateIssue(body);
        }

        private string GetJiraIssueDescription(List<string> logins, int unpaidOrderCount)
        {
            var login = string.Join(", ", logins);

            return $"La {login} ha raggiunto il numero di {unpaidOrderCount} su una quota massima di {unpaidOrderThreshold} ordini , è necessario:" + "\n" +
            "Coinvolgere il GdL(Prodotto, SDO, UL) nel caso in cui gli ordini insoluti fanno capo a 2 o più linee diverse altrimenti procedere con i punti successivi:" + "\n" +
            "- Sospendere tutte le linee del cliente" + "\n" +
            "- Sospendere la gestione automatica delle morosità(intranet)" + "\n" +
            "- Comunicare al cliente tramite PAT le ragioni della sospensione" + "\n" +
            "- Procedere alla dismisssione delle linee se il cliente non sana la situazione entro 10gg dall'invio della comunicazione";
        }

        public override void Reverse()
        {
        }

        class AlertDetails
        {
            public List<string> Logins { get; set; }
            public List<int> ServiceIds { get; set; }
            public List<int> OrderIds { get; set; }
        }
    }
}
