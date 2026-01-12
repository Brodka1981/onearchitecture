using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberBulkProvisioningEventToOperator : OperationBase<DTO.FiberServiceBulkProvisioningEventOperatorNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberServiceBulkProvisioningEventOperatorNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberBulkProvisioningEventToOperator(DTO.FiberServiceBulkProvisioningEventOperatorNotification parameter) : base(parameter) { }

        private readonly JiraNotificationHelper jiraHelper = new JiraNotificationHelper();

        private int serviceId;

        private ReadModel.FiberService service;
        private ReadModel.FiberServiceTechnicalInfo serviceTechnicalInfo;
        private ReadModel.Anagrafica customer;

        public override void Run()
        {
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            serviceId = Parameter.ServiceId;

            try
            {
                if (serviceId > 0)
                {
                    service = deliveryReadModelInterface.GetFiberService(serviceId);
                    serviceTechnicalInfo = deliveryReadModelInterface.GetFiberServiceTechnicalInfo(serviceId);
                    customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);
                }

                JiraIssueData issueData = GetIssueData();
                if (issueData != null)
                {
                    jiraHelper
                        .SetContext(service?.FiberServiceOrderCustomerTypeId)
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
                case DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningResponseImportCompleted:
                    description = new StringBuilder()
                            .AppendLine($"L'ordine {service.FirstOrderId} è stato inserito con successo su portale wholesale di Fastweb tramite procedura automatica.")
                            .AppendLine("Sono disponibili nel log eventi della pagina del servizio i dettagli dell'operazione.")
                            .AppendLine("E' necessario verificare che l'ordine sia disponibile su portale Fastweb (acquisito) e portare a termine la procedura di provisioning.")
                            .AppendLine()
                            .AppendLine()
                            .AppendLine(GetBody());

                    return new JiraIssueData
                    {
                        Summary = $"{service.FirstOrderId} Nuova Attivazione dati Fastweb inserita automaticamente su portale Wholesale",
                        Description = description.ToString(),
                        Label = "NUOVA_ATTIVAZIONE_FASTWEB_INSERITA_IN_BULK_SUL_PORTALE",
                        ExternalReferenceId = serviceId.ToString()
                    };

                case DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningOrderExportFailed:
                case DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningOrderUploadFailed:
                case DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningDownloadFailed:
                    description = new StringBuilder()
                            .AppendLine($"Si è verificato un errore durante l'elaborazione del file {Parameter.FileName}.")
                            .AppendLine("Di seguito la descrizione dell'errore da comunicare al supporto tecnico:")
                            .AppendLine($"{Parameter.Error}");

                    return new JiraIssueData
                    {
                        Summary = $"Errore durate il processamento del file {Parameter.FileName} per ordini bulk di Fastweb",
                        Description = description.ToString(),
                        Label = "ERRORE_PROCESSAMENTO_FILE_BULK_FASTWEB",
                        ExternalReferenceId = "Provisioning Connettività"
                    };

                case DTO.Enums.FiberServiceEventType.FastwebBulkProvisioningResponseImportFailed:
                    description = new StringBuilder()
                            .AppendLine($"Non è stato possibile completare la procedura d'inserimento automatico dell'ordine {service.FirstOrderId} su rete Fastweb.")
                            .AppendLine("Sono disponibili nel log eventi della pagina del servizio i dettagli dell'errore.")
                            .AppendLine("Pertanto è necessario eseguire l'attivazione di una nuova linea Fastweb con procedura manuale utilizzando il portale wholesale di Fastweb.")
                            .AppendLine()
                            .AppendLine()
                            .AppendLine(GetBody());

                    return new JiraIssueData
                    {
                        Summary = $"{service.FirstOrderId} Nuova Attivazione dati Fastweb da inserire su portale Wholesale",
                        Description = description.ToString(),
                        Label = "NUOVA_ATTIVAZIONE_FASTWEB_DA_INSERIRE_SUL_PORTALE",
                        ExternalReferenceId = serviceId.ToString()
                    };

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_EVENTTYPENOTSUPPORTED.AddPar(Parameter.EventType.ToString()));
            }
        }

        private string GetBody()
        {
            var provisioningOrderParameters = FastwebBulkProvisioning.OPBulkProvisioningExportOrders.ProvisioningOrderParameters.Get(service.FiberServiceOrderCustomerTypeId);

            StringBuilder description = new StringBuilder()
                            .AppendLine("Di seguito i dati di riferimento usati per l'ordine:")
                            .AppendLine($"* ID ordine: {service.FirstOrderId}")
                            .AppendLine($"* Tipo di attivazione: {GetActivationTypeDescription()}")
                            .AppendLine($"* Comune: {service.ActivationCity}")
                            .AppendLine($"* Via: {service.ActivationAddress}")
                            .AppendLine($"* Numero: {service.ActivationAddressNumber}")
                            .AppendLine($"* Tecnologia: {serviceTechnicalInfo.ProviderConnectionTypeCode}")
                            .AppendLine($"* Banda: {serviceTechnicalInfo.ProviderBandwidthCode}")
                            .AppendLine($"* Interfaccia: {serviceTechnicalInfo.ProviderDeviceCode ?? serviceTechnicalInfo.ProviderInterfaceCode}")
                            .AppendLine($"* Installazione CPE: {(serviceTechnicalInfo.ProviderDeviceCode != null ? "SI" : "NO")}")
                            .AppendLine("* Durata : 3 mesi")
                            .AppendLine($"* Selezionare classe di servizio 1 sotto Vlan Dati Multicos (User Vlan {service.Uvlan})")
                            .AppendLine($"* Protocollo Cliente: {Parameter.OLORequestId}")
                            .AppendLine($"* KIT di attivazione: {service.Kit}")
                            .AppendLine($"* SVLAN: {service.Svlan?.ToString()}")
                            .AppendLine($"* CVLAN: {service.Cvlan?.ToString()}")
                            .AppendLine($"* Nuovo cliente finale: {(!string.IsNullOrEmpty(customer?.Nome) ? customer.Nome + " " : string.Empty)}{customer?.CognomeRs ?? string.Empty}")
                            .AppendLine($"* Referente tecnico OLO: {service.ContactFirstName} {service.ContactLastName} {service.ContactPhoneNumber} {provisioningOrderParameters.EndCustomerTechPersonEmail}")
                            .AppendLine($"* Referente cliente finale: {service.ContactFirstName} {service.ContactLastName} {service.ContactPhoneNumber} {provisioningOrderParameters.EndCustomerContactEmail}");

            return description.ToString();
        }

        private string GetActivationTypeDescription()
        {
            switch (service.ActivationType)
            {
                case ReadModel.Enums.FiberServiceActivationType.NewActivation:
                case ReadModel.Enums.FiberServiceActivationType.NonMigrableActivation:
                    return "Delivery";

                case ReadModel.Enums.FiberServiceActivationType.Migration:
                    return "Migrazione";

                default:
                    return "-";
            }
        }

        public override void Reverse()
        {
        }
    }
}