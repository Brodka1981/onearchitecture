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
    public class OPNotifyFiberMigrationEventToOperator : OperationBase<DTO.FiberMigrationEventOperatorNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberMigrationEventOperatorNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberMigrationEventToOperator(DTO.FiberMigrationEventOperatorNotification parameter) : base(parameter) { }

        private readonly JiraNotificationHelper jiraHelper = new JiraNotificationHelper();

        ReadModel.FiberServiceMigration migration;

        public override void Run()
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            try
            {
                migration = deliveryReadModelInterface.GetFiberServiceMigration(Parameter.MigrationId);

                jiraHelper
                    .SetContext(migration.OrderCustomerType)
                    .CreateIssue(GetIssueData());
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
                case DTO.Enums.FiberServiceEventType.MigrationOutRequestReceived:
                    description = new StringBuilder()
                        .AppendLine($"E' arrivata una richiesta di migrazione per la seguente linea")
                        .Append("* Id risorsa: ")
                        .AppendLine(migration.CorCode)
                        .Append("* Data della richiesta: ")
                        .AppendLine(Parameter.NotificationDate.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                        .AppendLine()
                        .AppendLine("Si prega di effettuare i controlli gestionali necessari.");

                    return new JiraIssueData
                    {
                        Summary = $"{migration.CorCode} - Verifica richiesta di migrazione in uscita",
                        Description = description.ToString(),
                        Label = "MIGRAZIONE_IN_USCITA_FASE_2",
                        ExternalReferenceId = migration.ServiceId?.ToString() // in case of outgoing migration ServiceId may be not present
                    };

                case DTO.Enums.FiberServiceEventType.MigrationInFormalCheckFailed:
                case DTO.Enums.FiberServiceEventType.MigrationInManagementCheckFailed:
                    description = new StringBuilder()
                        .AppendLine($"E' arrivato un KO su una richiesta di migrazione")
                        .Append("* Codice ordine: ")
                        .AppendLine(migration.RequestOrderCode)
                        .Append("* Data della richiesta: ")
                        .AppendLine(Parameter.NotificationDate.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                        .Append("* Motivo rifiuto: ")
                        .AppendLine(Parameter.ReasonMessage)
                        .AppendLine()
                        .AppendLine("Si prega di effettuare i controlli necessari.");

                    return new JiraIssueData
                    {
                        Summary = $"{migration.RequestOrderCode} - OLO2OLO IN Migrazione scartata",
                        Description = description.ToString(),
                        Label = "MIGRAZIONE_IN_INGRESSO_FASE2",
                        ExternalReferenceId = migration.ServiceId.ToString() // in case of incoming migration ServiceId is always present
                    };

                case DTO.Enums.FiberServiceEventType.MigrationOutSessionCheckRequested:
                    description = new StringBuilder()
                        .AppendLine($"E' arrivata una richiesta per la verifica del codice sessione della seguente linea")
                        .Append("* Id risorsa: ")
                        .AppendLine(migration.CorCode)
                        .Append("* Codice sessione: ")
                        .AppendLine(migration.SessionCode)
                        .Append("* Data della richiesta: ")
                        .AppendLine(Parameter.NotificationDate.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture))
                        .AppendLine()
                        .AppendLine("Si prega di effettuare i controlli gestionali necessari.");

                    return new JiraIssueData
                    {
                        Summary = $"{migration.CorCode} - Verifica codice sessione",
                        Description = description.ToString(),
                        Label = "RICHIESTA_VERIFICA_CODICE_SESSIONE_FASE_3",
                        ExternalReferenceId = migration.ServiceId?.ToString() // in case of outgoing migration ServiceId may be not present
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