using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Globalization;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberVoiceServiceEventToOperator : OperationBase<DTO.FiberVoiceServiceEventOperatorNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberVoiceServiceEventOperatorNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberVoiceServiceEventToOperator(DTO.FiberVoiceServiceEventOperatorNotification parameter) : base(parameter) { }

        private readonly JiraNotificationHelper jiraHelper = new JiraNotificationHelper();

        private ReadModel.FiberService service;
        private ReadModel.FiberServiceVoice voiceService;

        public override void Run()
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            try
            {
                service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
                voiceService = deliveryReadModelInterface.GetFiberServiceVoice(Parameter.ServiceId);

                if (voiceService != null)
                {
                    var isLegacyVoice = !voiceService.ProvisioningStatus.HasValue
                        || voiceService.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.ManualActivation;

                    JiraIssueData issueData = isLegacyVoice ? GetIssueDataForLegacy() : GetIssueData();
                    if (issueData != null)
                    {
                        jiraHelper.CreateIssue(issueData);
                    }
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
                case DTO.Enums.FiberServiceEventType.VoiceActivationRequested:
                    if (voiceService.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.NewActivation)
                    {
                        description = new StringBuilder()
                            .AppendLine("Deve essere creato l'utente MessageNet per il seguente ordine")
                            .AppendLine("* Nuova linea voce")
                            .AppendLine($"* ID ordine: {service.FirstOrderId}");

                        return new JiraIssueData
                        {
                            Summary = $"{service.FirstOrderId} - Attivazione Fonia richiesta",
                            Description = description.ToString(),
                            Label = "CREAZIONE_UTENTE_NUOVA_FONIA",
                            ExternalReferenceId = service.ServiceID.ToString()
                        };
                    }
                    else
                    {
                        description = new StringBuilder()
                            .AppendLine("Deve essere creato l'utente MessageNet per il seguente ordine")
                            .AppendLine("* Number Portability")
                            .AppendLine($"* ID ordine: {service.FirstOrderId}");

                        return new JiraIssueData
                        {
                            Summary = $"{service.FirstOrderId} - Attivazione con Number portability Fonia richiesta",
                            Description = description.ToString(),
                            Label = "CREAZIONE_UTENTE_NUMBER_PORTABILITY_FONIA",
                            ExternalReferenceId = service.ServiceID.ToString()
                        };
                    }

                case DTO.Enums.FiberServiceEventType.VoiceMNDocumentRejected:
                    description = new StringBuilder()
                        .AppendLine("Si è verificato un errore in fase di provisioning Fonia")
                        .AppendLine($"* Evento: invalid_document")
                        .AppendLine($"* ID ordine: {service.FirstOrderId}")
                        .AppendLine($"* userid: {Parameter.Parameters["userId"]}")
                        .AppendLine($"* document_id: {Parameter.Parameters["documentId"]}")
                        .AppendLine($"* motivo: {Parameter.Parameters["reason"]}")
                        .AppendLine()
                        .AppendLine($"Procedere con la verifica.");

                    return new JiraIssueData
                    {
                        Summary = $"{service.FirstOrderId} - Errore provisioning Fonia",
                        Description = description.ToString(),
                        Label = "ERRORE_PROVISIONING_FONIA",
                        ExternalReferenceId = service.ServiceID.ToString()
                    };

                case DTO.Enums.FiberServiceEventType.VoiceActivationFailed:
                    description = new StringBuilder()
                        .AppendLine("La linea Voce relativa al seguente ordine")
                        .AppendLine($"* ID ordine: {service.FirstOrderId}")
                        .AppendLine()
                        .AppendLine($"non è stata attivata, l'attivazione è andata in errore.");

                    return new JiraIssueData
                    {
                        Summary = $"{service.FirstOrderId} - Errore attivazione Fonia",
                        Description = description.ToString(),
                        Label = "ERRORE_ATTIVAZIONE_FONIA",
                        ExternalReferenceId = service.ServiceID.ToString()
                    };

                case DTO.Enums.FiberServiceEventType.VoiceDeactivationFailed:
                    description = new StringBuilder()
                        .AppendLine("La linea Voce relativa al seguente ordine")
                        .AppendLine($"* ID ordine: {service.FirstOrderId}")
                        .AppendLine()
                        .AppendLine($"non è stata disattivata, la disattivazione è andata in errore.");

                    return new JiraIssueData
                    {
                        Summary = $"{service.FirstOrderId} - Errore disattivazione Fonia",
                        Description = description.ToString(),
                        Label = "ERRORE_DISATTIVAZIONE_FONIA",
                        ExternalReferenceId = service.ServiceID.ToString()
                    };
                
                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_EVENTTYPENOTSUPPORTED.AddPar(Parameter.EventType.ToString()));
            }
        }

        private JiraIssueData GetIssueDataForLegacy()
        {
            StringBuilder description;

            switch (Parameter.EventType)
            {
                case DTO.Enums.FiberServiceEventType.ActivationRequestSent:
                    if (service.ActivationType.IsMigration() && voiceService.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.Migration)
                    {
                        description = new StringBuilder()
                            .AppendLine("Deve essere eseguita la number portability per il seguente ordine")
                            .AppendLine("* La linea dati è in migrazione")
                            .AppendLine($"* ID ordine: {service.FirstOrderId}")
                            .AppendLine()
                            .AppendLine("Procedere con la richiesta dei documenti necessari alla NP.");

                        return new JiraIssueData
                        {
                            Summary = $"{service.FirstOrderId} - Richiesta preventiva documenti per la NP",
                            Description = description.ToString(),
                            Label = "ATTIVAZIONE_FONIA_PRELIMINARE_NUMBER_PORTABILITY",
                            ExternalReferenceId = service.ServiceID.ToString()
                        };
                    }
                    else
                    {
                        return null;
                    }

                case DTO.Enums.FiberServiceEventType.ActivationAccepted:
                case DTO.Enums.FiberServiceEventType.DacConfirmed:
                case DTO.Enums.FiberServiceEventType.ActivationResumeRequestSent:
                    if (service.ActivationType.IsMigration() && voiceService.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.Migration)
                    {
                        description = new StringBuilder()
                            .AppendLine("E' stata aggiornata la DAC per la migrazione della linea dati")
                            .AppendLine($"* ID ordine: {service.FirstOrderId}")
                            .AppendLine()
                            .AppendLine($"è stata aggiornata al {Parameter.EventDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}.")
                            .AppendLine()
                            .AppendLine("Se la Number Portability non è stata ancora avviata, creare una nuova NP e inserire la DAC comunicata, altrimenti aggiornare la DAC precedentemente inserita.");

                        return new JiraIssueData
                        {
                            Summary = $"{service.FirstOrderId} - Segnalazione DAC per la NP",
                            Description = description.ToString(),
                            Label = "ATTIVAZIONE_FONIA_NUMBER_PORTABILITY_NUOVA_DAC",
                            ExternalReferenceId = service.ServiceID.ToString()
                        };
                    }
                    else
                    {
                        return null;
                    }

                case DTO.Enums.FiberServiceEventType.LineActivated:
                    if ((service.VoiceIncluded || voiceService.VoiceServiceStatus == ReadModel.Enums.ServiceStatuses.ActivationNotStarted)
                        && service.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.NewActivation)
                    {
                        if (voiceService.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.ToBeActivated) // SWALSD-1332
                        {
                            return null;
                        }
                    }

                    if (voiceService.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.NewActivation)
                    {
                        description = new StringBuilder()
                            .AppendLine("Deve essere eseguita l'attivazione dell'opzione fonia per il seguente ordine")
                            .AppendLine("* Nuova linea dati")
                            .AppendLine($"* ID ordine: {service.FirstOrderId}");

                        return new JiraIssueData
                        {
                            Summary = $"{service.FirstOrderId} - Nuova attivazione Fonia",
                            Description = description.ToString(),
                            Label = "ATTIVAZIONE_FONIA_NUOVA_LINEA",
                            ExternalReferenceId = service.ServiceID.ToString()
                        };
                    }
                    else if (!service.ActivationType.IsMigration() && voiceService.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.Migration)
                    {
                        description = new StringBuilder()
                            .AppendLine("Deve essere eseguita la number portability per il seguente ordine")
                            .AppendLine("* Nuova linea dati")
                            .AppendLine($"* ID ordine: {service.FirstOrderId}")
                            .AppendLine()
                            .AppendLine("Procedere con la richiesta dei documenti necessari alla NP e successivamente eseguire la NP da portale.");

                        return new JiraIssueData
                        {
                            Summary = $"{service.FirstOrderId} - Nuova Number portability Fonia",
                            Description = description.ToString(),
                            Label = "ATTIVAZIONE_FONIA_NUMBER_PORTABILITY",
                            ExternalReferenceId = service.ServiceID.ToString()
                        };
                    }
                    else if (service.ActivationType.IsMigration() && voiceService.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.Migration)
                    {
                        description = new StringBuilder()
                            .AppendLine("La linea dati relativa al seguente ordine")
                            .AppendLine($"* ID ordine: {service.FirstOrderId}")
                            .AppendLine($"* ID number portability: {voiceService.MigrationCode}")
                            .AppendLine()
                            .AppendLine("è stata migrata ed è attiva.")
                            .AppendLine()
                            .AppendLine("Accedere al portale Messagenet e perfezionare il processo di number portability.");

                        return new JiraIssueData
                        {
                            Summary = $"{service.FirstOrderId} - Ultimare la Number Portabilty",
                            Description = description.ToString(),
                            Label = "ATTIVAZIONE_FONIA_NUMBER_PORTABILITY_PERFEZIONAMENTO",
                            ExternalReferenceId = service.ServiceID.ToString()
                        };
                    }
                    else
                    {
                        return null;
                    }

                case DTO.Enums.FiberServiceEventType.VoiceActivationRequested:
                    if (voiceService.VoiceServiceStatus == ReadModel.Enums.ServiceStatuses.ActivationNotStarted)
                    {
                        return null;
                    }

                    if (voiceService.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.NewActivation)
                    {
                        description = new StringBuilder()
                            .AppendLine("Deve essere eseguita l'attivazione dell'opzione fonia per il seguente ordine")
                            .AppendLine("* Nuova linea dati")
                            .AppendLine($"* ID ordine: {service.FirstOrderId}");

                        return new JiraIssueData
                        {
                            Summary = $"{service.FirstOrderId} - Nuova attivazione Fonia",
                            Description = description.ToString(),
                            Label = "ATTIVAZIONE_FONIA_NUOVA_LINEA",
                            ExternalReferenceId = service.ServiceID.ToString()
                        };
                    }
                    else if (voiceService.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.Migration)
                    {
                        description = new StringBuilder()
                            .AppendLine("Deve essere eseguita la number portability  per il seguente ordine")
                            .AppendLine("* Nuova linea dati")
                            .AppendLine($"* ID ordine: {service.FirstOrderId}")
                            .AppendLine("")
                            .AppendLine("Procedere con la richiesta dei documenti necessari alla NP e successivamente eseguire la NP da portale");

                        return new JiraIssueData
                        {
                            Summary = $"{service.FirstOrderId} - Nuova Number portability Fonia",
                            Description = description.ToString(),
                            Label = "ATTIVAZIONE_FONIA_NUMBER_PORTABILITY",
                            ExternalReferenceId = service.ServiceID.ToString()
                        };
                    }
                    else
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_EVENTTYPENOTSUPPORTED.AddPar(Parameter.EventType.ToString()));

                    break;

                case DTO.Enums.FiberServiceEventType.VoiceDeactivationRequested:
                    description = new StringBuilder()
                        .AppendLine("La linea Voce relativa al seguente ordine")
                        .AppendLine($"* ID ordine: {service.FirstOrderId}")
                        .AppendLine()
                        .AppendLine($"deve essere dismessa il giorno {Parameter.EventDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}.");

                    return new JiraIssueData
                    {
                        Summary = $"{service.FirstOrderId} - Dismissione servizio Fonia",
                        Description = description.ToString(),
                        Label = "DISATTIVAZIONE_FONIA",
                        ExternalReferenceId = service.ServiceID.ToString()
                    };
            }

            return null;
        }

        public override void Reverse()
        {
        }
    }
}