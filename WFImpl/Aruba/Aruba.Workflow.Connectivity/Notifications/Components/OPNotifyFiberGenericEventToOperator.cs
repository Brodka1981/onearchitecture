using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Globalization;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberGenericEventToOperator : OperationBase<DTO.FiberGenericEventOperatorNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberGenericEventOperatorNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberGenericEventToOperator(DTO.FiberGenericEventOperatorNotification parameter) : base(parameter) { }

        private readonly JiraNotificationHelper jiraHelper = new JiraNotificationHelper();

        private ReadModel.FiberService service;

        public override void Run()
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            try
            {
                service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);

                JiraIssueData issueData = GetIssueData();
                if (issueData != null)
                {
                    jiraHelper
                        .SetContext(service.FiberServiceOrderCustomerTypeId)
                        .CreateIssue(issueData);
                }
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
            StringBuilder description;

            switch (Parameter.EventType)
            {
                case DTO.Enums.FiberServiceEventType.LineDeactivationRequestSent:
                    description = new StringBuilder()
                        .AppendLine($"La linea {service.OFResourceId} è stata dismessa:")
                        .Append("* Data della dismissione: ")
                        .AppendLine(Parameter.EventDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));

                    return new JiraIssueData
                    {
                        Summary = $"{service.OFResourceId} - Dismissione Linea",
                        Description = description.ToString(),
                        Label = "DISMISSIONE_LINEA",
                        ExternalReferenceId = service.ServiceID.ToString()
                    };

                case DTO.Enums.FiberServiceEventType.LineActivated:
                    if (service.FiberServiceOrderCustomerTypeId == ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra)
                    {
                        return GetPianetaFibraLineActivatedIssueData();
                    }

                    if (service.IsMise)
                    {
                        return GetMiseLineActivatedIssueData();
                    }

                    return null;

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_EVENTTYPENOTSUPPORTED.AddPar(Parameter.EventType.ToString()));
            }
        }

        private JiraIssueData GetMiseLineActivatedIssueData()
        {
            return new JiraIssueData
            {
                Summary = $"{service.FirstOrderId} - Finalizzazione richiesta voucher MISE",
                Description = $"Il servizio associato all'ordine {service.FirstOrderId} è stato attivato pertanto è necessario chiudere la procedura MISE per richiedere il pagamento dei contributi governativi.",
                Label = "LINEA_ATTIVA_FINALIZZARE_MISE",
                ExternalReferenceId = service.ServiceID.ToString()
            };
        }

        private JiraIssueData GetPianetaFibraLineActivatedIssueData()
        {
            return new JiraIssueData
            {
                Summary = $"{service.FirstOrderId} - Espletato OK",
                Description = $"La linea relativa all'ordine {service.FirstOrderId} è stata attivata. {Environment.NewLine}Procedere con le verifiche necessarie.",
                Label = "ESPLETATO_OK",
                ExternalReferenceId = service.ServiceID.ToString()
            };
        }

        public override void Reverse()
        {
        }
    }
}