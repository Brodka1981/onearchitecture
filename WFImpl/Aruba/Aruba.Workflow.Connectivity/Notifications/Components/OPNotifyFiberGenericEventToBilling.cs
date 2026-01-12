using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Configuration;
using System.Globalization;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberGenericEventToBilling : OperationBase<DTO.FiberGenericEventBillingNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberGenericEventBillingNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberGenericEventToBilling(DTO.FiberGenericEventBillingNotification parameter) : base(parameter) { }

        private static readonly string Component = ConfigurationManager.AppSettings["Connectivity.JiraNotifications.Component.Billing"] ?? "Billing";

        private readonly JiraNotificationHelper jiraHelper = new JiraNotificationHelper();

        private ReadModel.FiberService service;

        public override void Run()
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            try
            {
                service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);

                jiraHelper.CreateIssue(GetIssueData());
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
            switch (Parameter.EventType)
            {
                case DTO.Enums.FiberServiceEventType.LineDeactivationRequestSent:
                    var description = new StringBuilder()
                        .AppendLine($"La linea {service.OFResourceId} è stata cessata per morosità:")
                        .Append("* Data Cessazione: ")
                        .AppendLine(Parameter.EventDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));

                    if (service.SuspendedOnUtc.HasValue)
                    {
                        description.Append("* Data Sospensione: ")
                            .AppendLine(service.SuspendedOnUtc.Value.ToLocalTime().ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
                    }

                    return new JiraIssueData
                    {
                        Summary = $"{service.OFResourceId} - Cessazione Fibra Aruba",
                        Description = description.ToString(),
                        Label = "FIBRA_CESSAZIONE_LINEA",
                        ExternalReferenceId = service.ServiceID.ToString(),
                        Component = Component
                    };

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_EVENTTYPENOTSUPPORTED.AddPar(Parameter.EventType.ToString()));
            }
        }

        public override void Reverse()
        {
        }
    }
}