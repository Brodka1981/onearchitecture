using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using OpenFiberChangeSetupService = Aruba.ServiceReferences.OpenFiberChangeSetupService;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.MigrationKit.Operations
{
    internal class OpenFiberUtilities
    {
        public class CreateRequestData
        {
            public ReadModel.FiberService Service { get; set; }
            public int WorkOrderId { get; set; }
            public string WorkOrderCodeOlo { get; set; }

            public string[] MultiCos { get; set; }
            public string TargetKit { get; set; }
            public int TargetSvlan { get; set; }
            public int TargetCvlan { get; set; }

            public DateTime ProcessingDateUtc { get; set; }
        }

        private readonly ServiceManager serviceManager = new ServiceManager();
        private readonly SoapPayloadSerializer operationPayloadSerializer = SoapPayloadSerializer.ForOperation(typeof(OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStream), "OLO_ChangeSetup_OpenStream");

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly MigrationKitUtilities migrationKitUtilities;

        public OpenFiberUtilities(DELIVERY_ReadModelInterface deliveryReadModelInterface, DELIVERY_ModelInterface deliveryModelInterface, MigrationKitUtilities migrationKitUtilities)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;
            this.deliveryModelInterface = deliveryModelInterface;
            this.migrationKitUtilities = migrationKitUtilities;
        }

        public string GenerateOLOCode(int workOrderId)
        {
            var oloCode = deliveryReadModelInterface.GetFiberServiceWorkOrder(workOrderId).OrderCodeOLO;

            if (string.IsNullOrEmpty(oloCode))
            {
                oloCode = $"{OpenFiberProvisioningConstants.OperatorCode}_WO{workOrderId}";
                deliveryModelInterface.SetFiberServiceWorkOrderOloCode(workOrderId, oloCode);
            }

            return oloCode;
        }

        public string GetNextNotificationId(int workOrderId, string workOrderCodeOlo)
        {
            int requestNumber = deliveryReadModelInterface.GetFiberServiceOperations(null, workOrderId, DTO.Enums.FiberServiceEventType.MigrationKitOpenFiberChangeTransientError, null).Count + 1;
            return $"{workOrderCodeOlo}_KITMIGRATION_{requestNumber}";
        }

        public OpenFiberProvisioningOperation SendProvisioningRequest(OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStream_Req request)
        {
            OpenFiberChangeSetupService.Response response;
            OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStreamClient changeSetupService = serviceManager.GetOpenFiberChangeSetupService();

            try
            {
                response = changeSetupService.OLO_ChangeSetup_OpenStream(request);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPENFIBERREQUESTFAILURE, ex);
            }

            return new OpenFiberProvisioningOperation
            {
                Request = request,
                Response = response
            };
        }

        public OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStream_Req CreateProvisioningRequest(CreateRequestData data)
        {
            return new OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStream_Req
            {
                CODICE_OPERATORE = OpenFiberProvisioningConstants.OperatorCode,
                CODICE_ORDINE_OLO = data.WorkOrderCodeOlo,
                DATA_NOTIFICA = data.ProcessingDateUtc.ToLocalTime(),
                ID_NOTIFICA = GetNextNotificationId(data.WorkOrderId, data.WorkOrderCodeOlo),
                ID_RISORSA = data.Service.OFResourceId,
                PROFILO = data.Service.OFProfile,
                VLAN = data.MultiCos.Select(cos => CreateProvisioningVlan(data, cos)).ToArray()
            };
        }

        private OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStreamVLAN CreateProvisioningVlan(CreateRequestData data, string targetPvlan)
        {
            return new OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStreamVLAN
            {
                KIT_CONSEGNA_VLAN = data.TargetKit,
                USER_VLAN = data.Service.Uvlan.ToString(),
                SERVICE_VLAN = data.TargetSvlan.ToString(),
                PROFILO_VLAN = targetPvlan,
                CUSTOMER_VLAN = data.TargetCvlan.ToString()
            };
        }

        public DTO.FiberServiceOperation GetOperationFromProvisioning(IWorkflowBase parentWorkflow, OpenFiberProvisioningOperation provisioningOperation, bool isSuccess, DateTime processingDateUtc, string details = null)
        {
            var result = provisioningOperation?.ToResult();

            return new DTO.FiberServiceOperation
            {
                RequestDateUtc = processingDateUtc,
                RequestNotificationId = provisioningOperation?.Request?.ID_NOTIFICA,
                RequestNotificationDateUtc = processingDateUtc,

                RequestSuccess = provisioningOperation != null,
                RequestPayload = operationPayloadSerializer.SerializeRequestToXml(provisioningOperation?.WrappedRequest),
                RequestContent = operationPayloadSerializer.SerializePayloadToJson(provisioningOperation?.Request),

                ResponseSuccess = result?.IsProvisioningSuccess ?? false,
                ResponseReasonCode = result?.ProvisioningResultCode,
                ResponseReasonMessage = result?.ProvisioningResultMessage,
                ResponsePayload = operationPayloadSerializer.SerializeResponseToXml(provisioningOperation?.WrappedResponse),
                ResponseContent = operationPayloadSerializer.SerializePayloadToJson(provisioningOperation?.Response),

                ProcessingSessionId = parentWorkflow.Message.SessionID,
                ProcessingMessageId = parentWorkflow.Message.MessageId,
                ProcessingManualExecution = false,

                ProcessingAttempt = 1,
                ProcessingSuccess = isSuccess,
                ProcessingDetails = details
            };
        }


        //private object CreateChangeOrderRequest()
        //{
        //    string contactFirstName;
        //    string contactLastName;
        //    string contactPhoneNumber;

        //    if (newContactData != null)
        //    {
        //        contactFirstName = newContactData.FirstName;
        //        contactLastName = newContactData.LastName;
        //        contactPhoneNumber = newContactData.PhoneNumber;
        //    }
        //    else
        //    {
        //        contactFirstName = service.ContactFirstName;
        //        contactLastName = service.ContactLastName;
        //        contactPhoneNumber = service.ContactPhoneNumber.ToString();
        //    }

        //    string technicalContactFirstName = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Common.TechnicalContactData.FirstName");
        //    string technicalContactLastName = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Common.TechnicalContactData.LastName");
        //    string technicalContactPhoneNumber = OpenFiberRequestHelper.TrimPhoneNumber(ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Common.TechnicalContactData.PhoneNumber"));
        //    string technicalContactEmail = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Common.TechnicalContactData.Email");
        //    string onFieldContactPhoneNumber = OpenFiberRequestHelper.TrimPhoneNumber(ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Common.OnFieldContactData.PhoneNumber"));

        //    switch (service.ActivationType)
        //    {
        //        case ReadModel.Enums.FiberServiceActivationType.Migration:
        //            var migDevices = new List<OpenFiberRecipientMigrationService.Rec_MigrationSetup_Apparato_Type>();
        //            if (!string.IsNullOrWhiteSpace(service.RouterOFDeviceType))
        //            {
        //                migDevices.Add(new OpenFiberRecipientMigrationService.Rec_MigrationSetup_Apparato_Type
        //                {
        //                    TIPOLOGIA_APPARATO = service.RouterOFDeviceType,
        //                    AZIONE_APPARATO = OpenFiberRecipientMigrationService.enum_AZIONE_APPARATO.Item1 // deliver and install
        //                });
        //            }

        //            var migAdditionalServices = new List<OpenFiberRecipientMigrationService.Rec_MigrationSetup_ServizioAggiuntivo_Type>
        //            {
        //                new OpenFiberRecipientMigrationService.Rec_MigrationSetup_ServizioAggiuntivo_Type
        //                {
        //                    NOME_SERVIZIO = OpenFiberRecipientMigrationService.enum_NOME_SERVIZIO.Item1, // custom install
        //                    INFORMAZIONI_SERVIZIO = OpenFiberRecipientMigrationService.enum_INFORMAZIONI_SERVIZIO.Item1 // on customer request during installation
        //                }
        //            };

        //            return new OpenFiberRecipientMigrationService.Rec_MigrationSetup_Req_Type
        //            {
        //                CODICE_OPERATORE_REC = OpenFiberProvisioningConstants.OperatorCode,
        //                CODICE_OPERATORE_WHS = OpenFiberProvisioningConstants.WholesaleOperatorCode,
        //                CODICE_ORDINE_REC = workOrderCodeOLO,
        //                DATA_NOTIFICA = processingDateUtc.ToLocalTime(),
        //                ID_NOTIFICA = GetNextNotificationId(),

        //                NOME_REFERENTE_TECNICO_OLO = technicalContactFirstName,
        //                COGNOME_REFERENTE_TECNICO_OLO = technicalContactLastName,
        //                TELEFONO_REFERENTE_TECNICO_OLO = OpenFiberRequestHelper.TrimPhoneNumber(technicalContactPhoneNumber),
        //                EMAIL_REFERENTE_TECNICO_OLO = technicalContactEmail,

        //                TELEFONO_REFERENTE_OLO_ONFIELD_NOTECH = OpenFiberRequestHelper.TrimPhoneNumber(onFieldContactPhoneNumber),

        //                NOME_CLIENTE = contactFirstName,
        //                COGNOME_CLIENTE = contactLastName,
        //                RECAPITO_TELEFONICO_CLIENTE_1 = OpenFiberRequestHelper.TrimPhoneNumber(contactPhoneNumber),

        //                COMPETENZA_QUARTO_REFERENTESpecified = true,
        //                COMPETENZA_QUARTO_REFERENTE = OpenFiberRecipientMigrationService.enum_COMPETENZA_QUARTO_REFERENTE.Item2,

        //                DATA_PREVISTA_ATTIVAZIONESpecified = true,
        //                DATA_PREVISTA_ATTIVAZIONE = initialActivationAppointmentDate.Date,

        //                SERVIZIO_FTTH = new OpenFiberRecipientMigrationService.Rec_MigrationSetup_Servizio_FTTH_Type
        //                {
        //                    TIPO_SERVIZO_FTTH = OpenFiberRecipientMigrationService.enum_TIPO_SERVIZO_FTTH.Item1,
        //                    PROFILO = provisioningParameters.OFProfile,
        //                    IDENTIFICATIVO_DEL_POP = provisioningParameters.Pop,
        //                    VLAN = provisioningParameters.MultiCos.Select(cos => new OpenFiberRecipientMigrationService.Rec_MigrationSetup_VLAN_Type
        //                    {
        //                        PROFILO_VLAN = cos,
        //                        KIT_CONSEGNA_VLAN = provisioningParameters.Kit,
        //                        SERVICE_VLAN = provisioningParameters.Svlan.ToString(),
        //                        CUSTOMER_VLAN = provisioningParameters.Cvlan.ToString(),
        //                        USER_VLAN = provisioningParameters.Uvlan.ToString()
        //                    }).ToArray()
        //                },

        //                DATI_MIGRAZIONE = new OpenFiberRecipientMigrationService.Rec_MigrationSetup_Dati_Migrazione_Type
        //                {
        //                    CODICE_SESSIONE = migrationData.SessionCode,
        //                    COR = migrationData.CorCode,
        //                    COS = migrationData.CosCode,
        //                    COW = migrationData.CowCode
        //                },

        //                NUMERAZIONI = migrationData.DirectoryNumbers != null && migrationData.DirectoryNumbers.Count > 0 ? migrationData.DirectoryNumbers.ToArray() : null,

        //                SERVIZI_OPZIONALI = new OpenFiberRecipientMigrationService.Rec_MigrationSetup_ServiziOpzionali_Type
        //                {
        //                    APPARATO = migDevices.Count > 0 ? migDevices.ToArray() : null,
        //                    SERVIZIO_AGGIUNTIVO = migAdditionalServices.Count > 0 ? migAdditionalServices.ToArray() : null
        //                }
        //            };

        //        default:
        //            var stdDevices = new List<OpenFiberActivationSetupService.ActivationSetup_OpenStream_ReqAPPARATO>();
        //            if (!string.IsNullOrWhiteSpace(service.RouterOFDeviceType))
        //            {
        //                stdDevices.Add(new OpenFiberActivationSetupService.ActivationSetup_OpenStream_ReqAPPARATO
        //                {
        //                    TIPOLOGIA_APPARATO = service.RouterOFDeviceType,
        //                    AZIONE_APPARATO = "1" // deliver and install
        //                });
        //            }

        //            var stdAdditionalServices = new List<OpenFiberActivationSetupService.ActivationSetup_OpenStream_ReqSERVIZIO_AGGIUNTIVO>
        //            {
        //                new OpenFiberActivationSetupService.ActivationSetup_OpenStream_ReqSERVIZIO_AGGIUNTIVO
        //                {
        //                    NOME_SERVIZIO = OpenFiberProvisioningConstants.CustomInstallationOFServiceName,
        //                    INFORMAZIONI_SERVIZIO = "1" // on customer request during installation
        //                }
        //            };
        //            if (!string.IsNullOrWhiteSpace(service.SupportOFServiceName))
        //            {
        //                stdAdditionalServices.Add(new OpenFiberActivationSetupService.ActivationSetup_OpenStream_ReqSERVIZIO_AGGIUNTIVO
        //                {
        //                    NOME_SERVIZIO = service.SupportOFServiceName,
        //                    INFORMAZIONI_SERVIZIO = "0" // include / activate
        //                });
        //            }

        //            return new OpenFiberActivationSetupService.ActivationSetup_OpenStream_Req
        //            {
        //                CODICE_OPERATORE = OpenFiberProvisioningConstants.OperatorCode,
        //                CODICE_ORDINE_OLO = workOrderCodeOLO,
        //                DATA_NOTIFICA = processingDateUtc.ToLocalTime(),
        //                ID_NOTIFICA = GetNextNotificationId(),

        //                NOME_REFERENTE_TECNICO_OLO = technicalContactFirstName,
        //                COGNOME_REFERENTE_TECNICO_OLO = technicalContactLastName,
        //                TELEFONO_REFERENTE_TECNICO_OLO = OpenFiberRequestHelper.TrimPhoneNumber(technicalContactPhoneNumber),
        //                EMAIL_REFERENTE_TECNICO_OLO = technicalContactEmail,

        //                TELEFONO_REFERENTE_OLO_ONFIELD_NOTECH = OpenFiberRequestHelper.TrimPhoneNumber(onFieldContactPhoneNumber),

        //                NOME_CLIENTE = contactFirstName,
        //                COGNOME_CLIENTE = contactLastName,
        //                RECAPITO_TELEFONICO_CLIENTE_1 = OpenFiberRequestHelper.TrimPhoneNumber(contactPhoneNumber),

        //                DATA_PREVISTA_ATTIVAZIONE = initialActivationAppointmentDate.Date,
        //                ID_BUILDING = activationBuildingId,

        //                PROFILO = provisioningParameters.OFProfile,
        //                IDENTIFICATIVO_DEL_POP = provisioningParameters.Pop,
        //                VLAN = provisioningParameters.MultiCos.Select(cos => new OpenFiberActivationSetupService.ActivationSetup_OpenStream_ReqVLAN
        //                {
        //                    PROFILO_VLAN = cos,
        //                    KIT_CONSEGNA_VLAN = provisioningParameters.Kit,
        //                    SERVICE_VLAN = provisioningParameters.Svlan.ToString(),
        //                    CUSTOMER_VLAN = provisioningParameters.Cvlan.ToString(),
        //                    USER_VLAN = provisioningParameters.Uvlan.ToString()
        //                }).ToArray(),

        //                APPARATO = stdDevices.Count > 0 ? stdDevices.ToArray() : null,
        //                SERVIZIO_AGGIUNTIVO = stdAdditionalServices.Count > 0 ? stdAdditionalServices.ToArray() : null
        //            };
        //    }
        //}

    }
}
