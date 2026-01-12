using Aruba.Business.DTO.Enums;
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
    public class OPNotifyOFDeliveryProblemToOperator : OperationBase<DTO.OFDeliveryProblemOperatorNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.OFDeliveryProblemOperatorNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyOFDeliveryProblemToOperator(DTO.OFDeliveryProblemOperatorNotification parameter) : base(parameter) { }

        private readonly JiraNotificationHelper jiraHelper = new JiraNotificationHelper();

        private bool isMigration;

        public override void Run()
        {
            string orderCodeOLO = Parameter.OrderCodeOLO;
            string status = GetStatus(Parameter.EventType);

            isMigration = Parameter.IsMigrationEvent;

            try
            {
                var data = new JiraIssueData
                {
                    Description = GetDescription(status),
                    Label = isMigration ? GetMigrationLabel(Parameter.EventType, Parameter.ReasonCode) : GetDeliveryLabel(Parameter.ReasonCode),
                    ExternalReferenceId = Parameter.ServiceId.ToString(),
                    Summary = $"{orderCodeOLO} - {status}"
                };

                jiraHelper
                    .SetContext(Parameter.ServiceId, new DELIVERY_ReadModelInterface(UserContext))
                    .CreateIssue(data);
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

        private static string GetDeliveryLabel(string reasonCode)
        {
            switch (reasonCode?.ToUpperInvariant().Trim())
            {
                case "A09":
                case "A10":
                case "A11":
                case "B00":
                case "B01":
                case "B02":
                case "B03":
                case "B04":
                case "B05":
                case "B07":
                case "D01":
                case "B08":
                case "C01":
                case "C02":
                case "C03":
                case "C04":
                case "C06":
                case "C15":
                case "D17":
                case "C24":
                case "D13":
                case "D14":
                case "C14":
                case "D18":
                case "C25":
                case "B09":
                case "D15":
                    return "WO_KO";

                case "C05":
                case "C09":
                case "C10":
                case "C11":
                case "C13":
                case "C26":
                    return "WO_SOSPESO_OF_NODAC";

                case "B06":
                case "B14":
                case "C12":
                case "D02":
                case "D03":
                case "D04":
                case "D05":
                case "D06":
                case "D07":
                case "D08":
                case "D09":
                case "D10":
                case "D11":
                case "D25":
                case "D26":
                case "D27":
                case "D28":
                    return "WO_SOSPESO_CAUSA_CLIENTE";

                default:
                    return null;
            }
        }

        private static string GetMigrationLabel(FiberServiceEventType eventType, string reasonCode)
        {
            switch (eventType)
            {
                case FiberServiceEventType.ActivationAcquireFailed:
                case FiberServiceEventType.ActivationAcceptFailed:
                case FiberServiceEventType.LineActivationFailed:
                    return "MIG_KO";

                case FiberServiceEventType.ActivationSuspended:
                    switch (reasonCode?.ToUpperInvariant().Trim())
                    {
                        case "C10":
                        case "C11":
                        case "C30":
                        case "C32":
                            return "WO_SOSPESO_OF_NODAC";

                        case "C12":
                        case "D02":
                        case "D03":
                        case "D04":
                        case "D05":
                        case "D07":
                        case "D08":
                        case "D11":
                            return "WO_SOSPESO_CAUSA_CLIENTE";

                        default:
                            return null;
                    }

                default:
                    return null;
            }
        }

        private static string GetStatus(FiberServiceEventType eventType)
        {
            switch (eventType)
            {
                case FiberServiceEventType.ActivationAcquireFailed:
                    return "Acquisito KO";

                case FiberServiceEventType.ActivationAcceptFailed:
                    return "Accettato KO";

                case FiberServiceEventType.ActivationSuspended:
                    return "Sospeso";

                case FiberServiceEventType.LineActivationFailed:
                    return "Espletato KO";

                case FiberServiceEventType.LineDeactivationFailed:
                    return "Cessato KO";

                case FiberServiceEventType.LineModificationFailed:
                    return "Modificato KO";
            }

            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_EVENTTYPENOTSUPPORTED.AddPar(eventType.ToString()));
        }

        private string GetDescription(string status)
        {
            var descriptionBuilder = new StringBuilder();

            if (isMigration)
            {
                descriptionBuilder.AppendLine("* Migrazione linea");
            }

            descriptionBuilder.Append("* Work Order: ")
                .AppendLine(Parameter.OrderCodeOLO)
                .Append("* Stato Ordine: ")
                .AppendLine(status)
                .Append("* Codice Motivazione: ")
                .AppendLine(Parameter.ReasonCode)
                .Append("* Motivazione: ")
                .AppendLine(Parameter.ReasonMessage);

            if (!isMigration)
            {
                descriptionBuilder.Append("* Pin intervento a vuoto: ")
                    .AppendLine(Parameter.PinCode);
            }

            descriptionBuilder.Append("* Note: ")
                .AppendLine(Parameter.Note)
                .Append("* Data notifica: ")
                .AppendLine(Parameter.NotificationDate.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));

            return descriptionBuilder.ToString();
        }

        public override void Reverse()
        {
        }
    }
}