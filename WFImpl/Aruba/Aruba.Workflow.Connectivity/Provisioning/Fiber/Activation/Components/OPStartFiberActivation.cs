using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Activation.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using OpenFiberActivationSetupService = Aruba.ServiceReferences.OpenFiberActivationSetupService;
using OpenFiberRecipientMigrationService = Aruba.ServiceReferences.OpenFiberRecipientMigrationService;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPStartFiberActivation : OperationBase<DTO.StartFiberActivationRequest, ReadModel.FiberProvisioningOperationResult, NullWorkflowOperationValidator<DTO.StartFiberActivationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPStartFiberActivation(DTO.StartFiberActivationRequest parameter) : base(parameter) { }

        private static readonly string OperationServiceNoteStandard = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Activation.Start.NoteContent") ?? "WFStartFiberActivation";
        private static readonly string OperationServiceNoteMigration = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.IncomingMigration.WhsPhase.NoteContent") ?? "WFStartFiberActivation";
        private static readonly int MigrationSessionCodeValidityWorkDays = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Activation.Migration.SessionCodeValidityWorkDays").ToInt(12);

        private static readonly ReadModel.Enums.FiberServiceWorkOrderStatus[] AllowedExistingWorkOrderStatuses = {
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationNotStarted,
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcquireFailed,
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationAcceptFailed,
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCancelled,
            ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCompleteFailed
        };

        private static readonly ReadModel.Enums.FiberServiceWorkOrderStatus[] AllowedInitialMigrationStatuses =
        {
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInWhsNotStarted,
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oFormalVerifyCompleted,
            ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInO2oMgmtVerifyCompleted
        };

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private CONNECTIVITY_ReadModelInterface connectivityReadModelInterface;
        private ActivationOperationHelper activationOperationHelper;
        private ServiceOperationHelper serviceOperationHelper;
        private ServiceProvisioningLock serviceProvisioningLock;
        private MigrationProvisioningLock migrationProvisioningLock;
        private FiberProvisioningProfileResolver provisioningProfileResolver;

        private DateTime processingDateUtc;
        private bool isAutomaticExecution;
        private bool isMigration;
        private int serviceId;
        private DTO.StartFiberActivationRequestActivationData newActivationData;
        private DTO.StartFiberActivationRequestContactData newContactData;
        private DateTime initialActivationAppointmentDate;
        private string activationBuildingId;
        private ReadModel.ConnectivityAddressCoverageData installationAddressData;
        private ReadModel.FiberService service;
        private ReadModel.FiberServiceMigration migrationData;
        private int? workOrderId;
        private string workOrderCodeOLO;
        private int orderId;
        private ProvisioningParameters provisioningParameters;
        private ProvisioningOperation provisioningOperation;
        private ProvisioningRequestParameters provisioningRequestParameters;
        private int? serviceOperationId;

        private ReadModel.FiberServiceWorkOrder routerDeliveryWorkOrder = null;

        private bool changeInternalStatusOnError = false;
        private bool setActivationStarted = true;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            connectivityReadModelInterface = new CONNECTIVITY_ReadModelInterface(UserContext);
            serviceProvisioningLock = new ServiceProvisioningLock(deliveryModelInterface);
            migrationProvisioningLock = new MigrationProvisioningLock(deliveryModelInterface);
            activationOperationHelper = new ActivationOperationHelper(deliveryReadModelInterface);
            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);
            provisioningProfileResolver = new FiberProvisioningProfileResolver(deliveryReadModelInterface);

            processingDateUtc = DateTime.UtcNow;
            isAutomaticExecution = Parameter.IsAutomaticRequest;
            serviceId = Parameter.ServiceId;

            changeInternalStatusOnError = isAutomaticExecution;

            try
            {
                serviceProvisioningLock.Set(serviceId);
                SetProvisioningContext();

                SaveAdditionalData();

                provisioningOperation = PerformProvisioning();
                Result = provisioningOperation.ToResult();

                ProcessProvisioningResult();

                provisioningOperation.EnsureSuccess();
                ReleaseProvisioningLock();

                NotifyCustomer();
            }
            catch (WorkflowOperationException ex)
            {
                StoreError(ex.SystemException, ex.MessageCode);
                throw;
            }
            catch (Exception ex)
            {
                StoreError(ex);
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONFAILURE, ex);
            }
        }

        private void SetProvisioningContext()
        {
            service = deliveryReadModelInterface.GetFiberService(serviceId);

            isMigration = service.ActivationType.IsMigration();
            setActivationStarted = service.Provider != ReadModel.Enums.FiberServiceProvider.Fastweb;

            newActivationData = Parameter.NewActivationData;
            newContactData = Parameter.NewContactData;

            provisioningRequestParameters = ProvisioningRequestParameters.Get(service.FiberServiceOrderCustomerTypeId);

            if (!isAutomaticExecution && service.InternalStatus == ReadModel.Enums.ServiceStatuses.NotActive)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_ACTIVATIONORDERNOTPROCESSED);
            }

            if (isMigration)
            {
                if (service.ActivatingMigrationId.HasValue && Parameter.MigrationId.HasValue && service.ActivatingMigrationId != Parameter.MigrationId)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_WHSMIGRATIONALREADYSTARTED);
                }

                if (!service.ActivatingMigrationId.HasValue && !Parameter.MigrationId.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_MIGRATIONNOTSPECIFIED);
                }

                int migrationId = service.ActivatingMigrationId ?? Parameter.MigrationId.Value;
                migrationProvisioningLock.Set(migrationId);
                migrationData = deliveryReadModelInterface.GetFiberServiceMigration(migrationId);

                bool isOFPhaseRestart = migrationData.WorkOrderStatus == ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInWhsStarted;

                if (!isOFPhaseRestart && !AllowedInitialMigrationStatuses.Contains(migrationData.WorkOrderStatus.Value))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERMIGRATION_OPERATIONNOTALLOWED.AddPar(migrationData.WorkOrderStatus));
                }

                if (string.IsNullOrWhiteSpace(migrationData.SessionCode) || !migrationData.VerificationDeadlineOnUtc.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_MIGSESSIONCODENOTPRESENT);
                }

                if (DateTime.Now < migrationData.VerificationDeadlineOnUtc.Value)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_MIGSESSIONCODENOTVALID);
                }

                if (!isOFPhaseRestart && DateTime.Now >= migrationData.VerificationDeadlineOnUtc.Value.AddWorkDays(MigrationSessionCodeValidityWorkDays))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_MIGSESSIONCODEEXPIRED);
                }

                SetWhsMigrationInitialState();
            }

            ReadModel.FiberServiceWorkOrder existingWorkOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(serviceId, DTO.Enums.FiberServiceWorkOrderType.Activation);
            if (existingWorkOrder != null)
            {
                if (!AllowedExistingWorkOrderStatuses.Contains(existingWorkOrder.Status))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_OPERATIONNOTALLOWED.AddPar(existingWorkOrder.Status));
                }

                if (existingWorkOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationNotStarted)
                {
                    workOrderId = existingWorkOrder.WorkOrderId;
                    workOrderCodeOLO = existingWorkOrder.OrderCodeOLO;
                }

                orderId = existingWorkOrder.OrderId.Value;
            }
            else
            {
                orderId = service.FirstOrderId.Value;
            }

            if (!isAutomaticExecution)
            {
                ReadModel.ServiceOrderProcessingInfo activationOrderProcessingInfo = deliveryReadModelInterface.GetServiceOrderProcessingInfo(serviceId, orderId);
                if (activationOrderProcessingInfo == null || !activationOrderProcessingInfo.IsCompleted)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_ACTIVATIONORDERNOTPROCESSED);
                }
            }

            if (!workOrderId.HasValue)
            {
                int activationNumber = GetAttemptNumber();

                workOrderCodeOLO = GenerateOLOCode(activationNumber);
                workOrderId = CreateWorkOrder(activationNumber);
            }

            activationBuildingId = newActivationData?.ActivationBuildingId ?? service.ActivationBuildingId;
            installationAddressData = connectivityReadModelInterface.GetAddressCoverageData(service.ConnectionType, service.ActivationEgonAddressNumberId, activationBuildingId);
            if (installationAddressData == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_INSTALLADDRESSNOTFOUND);
            }

            provisioningParameters = AssignProvisioningParameters();
            initialActivationAppointmentDate = GetInitialActivationAppointmentDay();

            if (service.RouterTypeCode != null && service.RouterOFDeviceType == null)
            {
                routerDeliveryWorkOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(serviceId, DTO.Enums.FiberServiceWorkOrderType.RouterDelivery);
            }
        }

        private ProvisioningOperation PerformProvisioning()
        {
            switch (service.Provider)
            {
                case ReadModel.Enums.FiberServiceProvider.Fastweb:
                    return ProvisioningOperation.EmptySuccess();

                default:
                    return SendProvisioningRequest(CreateProvisioningRequest());
            }
        }

        private void ProcessProvisioningResult()
        {
            StoreOperation(false);

            SaveProvisioningResult();
            changeInternalStatusOnError = false;

            if (!isAutomaticExecution && Result.IsProvisioningSuccess)
            {
                AddOperationServiceNote();
            }

            StoreOperation(true);
        }

        private void SaveProvisioningResult()
        {
            DTO.Enums.ServiceStatus internalServiceStatus = Result.IsProvisioningSuccess ? DTO.Enums.ServiceStatus.Activating : DTO.Enums.ServiceStatus.ActivatingError;

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceConnectivityStatus(serviceId, DTO.Enums.ConnectivityServiceStatus.Activating);
                deliveryModelInterface.SetFiberServiceInternalStatus(serviceId, internalServiceStatus, processingDateUtc);

                if (Result.IsProvisioningSuccess && setActivationStarted)
                {
                    deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId.Value, DTO.Enums.FiberServiceWorkOrderStatus.ActivationStarted, processingDateUtc);

                    if (isMigration && migrationData.WorkOrderStatus != ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationInWhsStarted)
                    {
                        deliveryModelInterface.UpdateFiberServiceWorkOrder(migrationData.WorkOrderId.Value, DTO.Enums.FiberServiceWorkOrderStatus.MigrationInWhsStarted, processingDateUtc, processingDateUtc);
                    }

                    if (isMigration && service.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.Migration && routerDeliveryWorkOrder?.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterDeliveryNotAllowed)
                    {
                        RequestRouterDelivery();
                    }
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }
        }

        private void SaveAdditionalData()
        {
            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceActivationAppointmentDate(serviceId, initialActivationAppointmentDate, ActivationAppointmentDateUtility.GetInitialStatus(isMigration));
                deliveryModelInterface.SetFiberServiceOFServiceId(serviceId, null); // clear ID_SERVIZIO received from OF during previous activation attempt (if any)

                if (setActivationStarted)
                {
                    deliveryModelInterface.SetFiberServiceActivationRequested(serviceId, processingDateUtc);
                }

                if (newActivationData != null)
                {
                    deliveryModelInterface.SetFiberServiceActivationAddress(
                        serviceId,
                        newActivationData.ActivationBuildingId,
                        newActivationData.ActivationAddress,
                        newActivationData.ActivationAddressNumber,
                        service.ActivationCity,
                        service.ActivationZipCode,
                        service.ActivationProvinceCode
                    );

                    deliveryModelInterface.SetFiberServiceAreaCode(serviceId, installationAddressData.AreaCode);
                }

                if (newContactData != null)
                {
                    deliveryModelInterface.SetFiberServiceContactData(serviceId, newContactData.FirstName, newContactData.LastName, newContactData.PhoneNumber, newContactData.PhoneCountryCode);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }
        }

        private ProvisioningOperation SendProvisioningRequest(object request)
        {
            switch (service.ActivationType)
            {
                case ReadModel.Enums.FiberServiceActivationType.Migration:
                    var migSerializer = SoapPayloadSerializer.ForOperation(typeof(OpenFiberRecipientMigrationService.RecipientMigrationService), "Rec_MigrationSetup");
                    var migRequest = (OpenFiberRecipientMigrationService.Rec_MigrationSetup_Req_Type)request;
                    var migResponse = activationOperationHelper.SendProvisioningRequest(serviceManager => serviceManager.GetOpenFiberRecipientMigrationService().Rec_MigrationSetup(migRequest));
                    return ProvisioningOperation.Create(migRequest, migResponse, migSerializer);

                default:
                    var stdSerializer = SoapPayloadSerializer.ForOperation(typeof(OpenFiberActivationSetupService.PortType), "OLO_ActivationSetup_OpenStream");
                    var stdRequest = (OpenFiberActivationSetupService.ActivationSetup_OpenStream_Req)request;
                    var stdResponse = activationOperationHelper.SendProvisioningRequest(serviceManager => serviceManager.GetOpenFiberActivationSetupService().OLO_ActivationSetup_OpenStream(stdRequest));
                    return ProvisioningOperation.Create(stdRequest, stdResponse, stdSerializer);
            }
        }

        private object CreateProvisioningRequest()
        {
            string contactFirstName;
            string contactLastName;
            string contactPhoneNumber;

            if (newContactData != null)
            {
                contactFirstName = newContactData.FirstName;
                contactLastName = newContactData.LastName;
                contactPhoneNumber = newContactData.PhoneNumber;
            }
            else
            {
                contactFirstName = service.ContactFirstName;
                contactLastName = service.ContactLastName;
                contactPhoneNumber = service.ContactPhoneNumber.ToString();
            }

            switch (service.ActivationType)
            {
                case ReadModel.Enums.FiberServiceActivationType.Migration:
                    var migDevices = new List<OpenFiberRecipientMigrationService.Rec_MigrationSetup_Apparato_Type>();
                    if (!string.IsNullOrWhiteSpace(service.RouterOFDeviceType))
                    {
                        migDevices.Add(new OpenFiberRecipientMigrationService.Rec_MigrationSetup_Apparato_Type
                        {
                            TIPOLOGIA_APPARATO = service.RouterOFDeviceType,
                            AZIONE_APPARATO = OpenFiberRecipientMigrationService.enum_AZIONE_APPARATO.Item1 // deliver and install
                        });
                    }

                    var migAdditionalServices = new List<OpenFiberRecipientMigrationService.Rec_MigrationSetup_ServizioAggiuntivo_Type>
                    {
                        new OpenFiberRecipientMigrationService.Rec_MigrationSetup_ServizioAggiuntivo_Type
                        {
                            NOME_SERVIZIO = OpenFiberRecipientMigrationService.enum_NOME_SERVIZIO.Item1, // custom install
                            INFORMAZIONI_SERVIZIO = OpenFiberRecipientMigrationService.enum_INFORMAZIONI_SERVIZIO.Item1 // on customer request during installation
                        }
                    };

                    return new OpenFiberRecipientMigrationService.Rec_MigrationSetup_Req_Type
                    {
                        CODICE_OPERATORE_REC = OpenFiberProvisioningConstants.OperatorCode,
                        CODICE_OPERATORE_WHS = OpenFiberProvisioningConstants.WholesaleOperatorCode,
                        CODICE_ORDINE_REC = workOrderCodeOLO,
                        DATA_NOTIFICA = processingDateUtc.ToLocalTime(),
                        ID_NOTIFICA = GetNextNotificationId(),

                        NOME_REFERENTE_TECNICO_OLO = provisioningRequestParameters.TechnicalContactFirstName,
                        COGNOME_REFERENTE_TECNICO_OLO = provisioningRequestParameters.TechnicalContactLastName,
                        TELEFONO_REFERENTE_TECNICO_OLO = OpenFiberRequestHelper.TrimPhoneNumber(provisioningRequestParameters.TechnicalContactPhoneNumber),
                        EMAIL_REFERENTE_TECNICO_OLO = provisioningRequestParameters.TechnicalContactEmail,

                        TELEFONO_REFERENTE_OLO_ONFIELD_NOTECH = OpenFiberRequestHelper.TrimPhoneNumber(provisioningRequestParameters.OnFieldContactPhoneNumber),

                        NOME_CLIENTE = contactFirstName,
                        COGNOME_CLIENTE = contactLastName,
                        RECAPITO_TELEFONICO_CLIENTE_1 = OpenFiberRequestHelper.TrimPhoneNumber(contactPhoneNumber),

                        COMPETENZA_QUARTO_REFERENTESpecified = true,
                        COMPETENZA_QUARTO_REFERENTE = OpenFiberRecipientMigrationService.enum_COMPETENZA_QUARTO_REFERENTE.Item2,

                        DATA_PREVISTA_ATTIVAZIONESpecified = true,
                        DATA_PREVISTA_ATTIVAZIONE = initialActivationAppointmentDate.Date,

                        SERVIZIO_FTTH = new OpenFiberRecipientMigrationService.Rec_MigrationSetup_Servizio_FTTH_Type
                        {
                            TIPO_SERVIZO_FTTH = OpenFiberRecipientMigrationService.enum_TIPO_SERVIZO_FTTH.Item1,
                            PROFILO = provisioningParameters.OFProfile,
                            IDENTIFICATIVO_DEL_POP = provisioningParameters.Pop,
                            VLAN = provisioningParameters.MultiCos.Select(cos => new OpenFiberRecipientMigrationService.Rec_MigrationSetup_VLAN_Type
                            {
                                PROFILO_VLAN = cos,
                                KIT_CONSEGNA_VLAN = provisioningParameters.Kit,
                                SERVICE_VLAN = provisioningParameters.Svlan.ToString(),
                                CUSTOMER_VLAN = provisioningParameters.Cvlan.ToString(),
                                USER_VLAN = provisioningParameters.Uvlan.ToString()
                            }).ToArray()
                        },

                        DATI_MIGRAZIONE = new OpenFiberRecipientMigrationService.Rec_MigrationSetup_Dati_Migrazione_Type
                        {
                            CODICE_SESSIONE = migrationData.SessionCode,
                            COR = migrationData.CorCode,
                            COS = migrationData.CosCode,
                            COW = migrationData.CowCode
                        },

                        NUMERAZIONI = migrationData.DirectoryNumbers != null && migrationData.DirectoryNumbers.Count > 0 ? migrationData.DirectoryNumbers.ToArray() : null,

                        SERVIZI_OPZIONALI = new OpenFiberRecipientMigrationService.Rec_MigrationSetup_ServiziOpzionali_Type
                        {
                            APPARATO = migDevices.Count > 0 ? migDevices.ToArray() : null,
                            SERVIZIO_AGGIUNTIVO = migAdditionalServices.Count > 0 ? migAdditionalServices.ToArray() : null
                        }
                    };

                default:
                    var stdDevices = new List<OpenFiberActivationSetupService.ActivationSetup_OpenStream_ReqAPPARATO>();
                    if (!string.IsNullOrWhiteSpace(service.RouterOFDeviceType))
                    {
                        stdDevices.Add(new OpenFiberActivationSetupService.ActivationSetup_OpenStream_ReqAPPARATO
                        {
                            TIPOLOGIA_APPARATO = service.RouterOFDeviceType,
                            AZIONE_APPARATO = "1" // deliver and install
                        });
                    }

                    var stdAdditionalServices = new List<OpenFiberActivationSetupService.ActivationSetup_OpenStream_ReqSERVIZIO_AGGIUNTIVO>
                    {
                        new OpenFiberActivationSetupService.ActivationSetup_OpenStream_ReqSERVIZIO_AGGIUNTIVO
                        {
                            NOME_SERVIZIO = OpenFiberProvisioningConstants.CustomInstallationOFServiceName,
                            INFORMAZIONI_SERVIZIO = "1" // on customer request during installation
                        }
                    };
                    if (!string.IsNullOrWhiteSpace(service.SupportOFServiceName))
                    {
                        stdAdditionalServices.Add(new OpenFiberActivationSetupService.ActivationSetup_OpenStream_ReqSERVIZIO_AGGIUNTIVO
                        {
                            NOME_SERVIZIO = service.SupportOFServiceName,
                            INFORMAZIONI_SERVIZIO = "0" // include / activate
                        });
                    }

                    return new OpenFiberActivationSetupService.ActivationSetup_OpenStream_Req
                    {
                        CODICE_OPERATORE = OpenFiberProvisioningConstants.OperatorCode,
                        CODICE_ORDINE_OLO = workOrderCodeOLO,
                        DATA_NOTIFICA = processingDateUtc.ToLocalTime(),
                        ID_NOTIFICA = GetNextNotificationId(),

                        NOME_REFERENTE_TECNICO_OLO = provisioningRequestParameters.TechnicalContactFirstName,
                        COGNOME_REFERENTE_TECNICO_OLO = provisioningRequestParameters.TechnicalContactLastName,
                        TELEFONO_REFERENTE_TECNICO_OLO = OpenFiberRequestHelper.TrimPhoneNumber(provisioningRequestParameters.TechnicalContactPhoneNumber),
                        EMAIL_REFERENTE_TECNICO_OLO = provisioningRequestParameters.TechnicalContactEmail,

                        TELEFONO_REFERENTE_OLO_ONFIELD_NOTECH = OpenFiberRequestHelper.TrimPhoneNumber(provisioningRequestParameters.OnFieldContactPhoneNumber),

                        NOME_CLIENTE = contactFirstName,
                        COGNOME_CLIENTE = contactLastName,
                        RECAPITO_TELEFONICO_CLIENTE_1 = OpenFiberRequestHelper.TrimPhoneNumber(contactPhoneNumber),

                        DATA_PREVISTA_ATTIVAZIONE = initialActivationAppointmentDate.Date,
                        ID_BUILDING = activationBuildingId,

                        PROFILO = provisioningParameters.OFProfile,
                        IDENTIFICATIVO_DEL_POP = provisioningParameters.Pop,
                        VLAN = provisioningParameters.MultiCos.Select(cos => new OpenFiberActivationSetupService.ActivationSetup_OpenStream_ReqVLAN
                        {
                            PROFILO_VLAN = cos,
                            KIT_CONSEGNA_VLAN = provisioningParameters.Kit,
                            SERVICE_VLAN = provisioningParameters.Svlan.ToString(),
                            CUSTOMER_VLAN = provisioningParameters.Cvlan.ToString(),
                            USER_VLAN = provisioningParameters.Uvlan.ToString()
                        }).ToArray(),

                        APPARATO = stdDevices.Count > 0 ? stdDevices.ToArray() : null,
                        SERVIZIO_AGGIUNTIVO = stdAdditionalServices.Count > 0 ? stdAdditionalServices.ToArray() : null
                    };
            }
        }

        private ProvisioningParameters AssignProvisioningParameters()
        {
            ReadModel.Enums.FiberServiceAdditionalServiceType? extraBandwidthType = deliveryReadModelInterface.GetFiberServiceAdditionalServices(serviceId)
                .SingleOrDefault(srv => srv.IsExtraBandwidth && srv.ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeActivated)?.AdditionalServiceType;

            ReadModel.FiberServiceProfile provisioningProfile = provisioningProfileResolver.GetProfile(
                fiberType: service.FiberServiceType,
                connectionType: service.ConnectionType,
                connectionTypeVariant: service.ConnectionTypeVariant,
                areaCode: installationAddressData.AreaCode,
                extraBandwidthType: extraBandwidthType
            );

            if (provisioningProfile == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_PROVISIONINGPROFILENOTFOUND.AddPar(
                    service.FiberServiceTypeCode,
                    service.ConnectionTypeCode,
                    service.ConnectionTypeVariantCode ?? string.Empty,
                    installationAddressData.AreaCode,
                    extraBandwidthType?.ToString().ToUpperInvariant() ?? string.Empty
                ));
            }

            if (!service.ProfileId.HasValue || service.ProfileId.Value != provisioningProfile.ProfileId || !service.Uvlan.HasValue)
            {
                try
                {
                    deliveryModelInterface.SetFiberServiceProvisioningParameters(
                        serviceId,
                        provisioningProfile.ProfileId,
                        service.Pop,
                        service.Kit,
                        provisioningProfile.UserVlan,
                        service.Svlan,
                        service.Cvlan
                    );
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_PROVISIONINGPARAMSASSIGNMENTFAILURE, ex);
                }
            }

            string provisioningPop = service.Pop;
            if (string.IsNullOrWhiteSpace(provisioningPop))
            {
                switch (service.Provider)
                {
                    case ReadModel.Enums.FiberServiceProvider.Fastweb:
                        provisioningPop = deliveryReadModelInterface.GetFiberServicePopByProvinceCode(service.ConnectionType, installationAddressData.ProvinceCode);
                        break;

                    default:
                        provisioningPop = installationAddressData.Pop;
                        break;
                }

                if (string.IsNullOrWhiteSpace(provisioningPop))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_POPNOTFOUND.AddPar(service.ConnectionType, installationAddressData.ProvinceCode ?? "-"));
                }
            }

            AssignedVlan assignedVlan = GetAssignedVlan(provisioningPop);
            if (assignedVlan.IsNewAssignment)
            {
                try
                {
                    deliveryModelInterface.SetFiberServiceProvisioningParameters(
                        serviceId,
                        provisioningProfile.ProfileId,
                        assignedVlan.Pop,
                        assignedVlan.Kit,
                        provisioningProfile.UserVlan,
                        assignedVlan.Svlan,
                        assignedVlan.Cvlan
                    );
                }
                catch (Exception ex)
                {
                    RestoreAssignedVlan(assignedVlan);

                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_PROVISIONINGPARAMSASSIGNMENTFAILURE, ex);
                }
            }

            return new ProvisioningParameters
            {
                ProfileId = provisioningProfile.ProfileId,
                OFProfile = provisioningProfile.OFProfile,
                MultiCos = provisioningProfile.MultiCos,
                Pop = assignedVlan.Pop,
                Kit = assignedVlan.Kit,
                Svlan = assignedVlan.Svlan,
                Cvlan = assignedVlan.Cvlan,
                Uvlan = provisioningProfile.UserVlan
            };
        }

        private AssignedVlan GetAssignedVlan(string pop)
        {
            if (service.Cvlan.HasValue)
            {
                if (string.IsNullOrWhiteSpace(service.Pop) || string.IsNullOrWhiteSpace(service.Kit) || !service.Svlan.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_PROVISIONINGPARAMSINCOMPLETE);
                }

                return new AssignedVlan
                {
                    IsNewAssignment = false,
                    Pop = service.Pop,
                    Kit = service.Kit,
                    Svlan = service.Svlan.Value,
                    Cvlan = service.Cvlan.Value
                };
            }

            ReadModel.FiberServiceCvlan assignedVlan;
            try
            {
                assignedVlan = deliveryReadModelInterface.GetAndLockFiberServiceCvlan(pop);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_CVLANASSIGNMENTFAILURE, ex);
            }

            return new AssignedVlan
            {
                IsNewAssignment = true,
                Pop = assignedVlan.Pop,
                Kit = assignedVlan.Kit,
                Svlan = assignedVlan.Svlan,
                Cvlan = assignedVlan.Cvlan
            };
        }

        private void RestoreAssignedVlan(AssignedVlan vlan)
        {
            try
            {
                deliveryModelInterface.SetFiberServiceCvlanFree(vlan.Pop, vlan.Kit, vlan.Svlan, vlan.Cvlan);
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_CVLANRESTOREFAILURE
                    .AddPar(vlan.Pop, vlan.Kit, vlan.Svlan, vlan.Cvlan), ex);
            }
        }

        private DateTime GetInitialActivationAppointmentDay()
        {
            if (newActivationData != null)
            {
                return newActivationData.ActivationAppointmentDay.Date;
            }

            if (!installationAddressData.NumDaysSla.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_INSTALLADDRESSUNAVAILABLE);
            }

            return ActivationAppointmentDateUtility.GetInitialDate(isMigration, installationAddressData);
        }

        private int CreateWorkOrder(int activationNumber)
        {
            int workOrderId;

            try
            {
                deliveryModelInterface.BeginTransaction();

                workOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
                {
                    OrderCodeOLO = workOrderCodeOLO,
                    Type = DTO.Enums.FiberServiceWorkOrderType.Activation,
                    FiberServiceId = serviceId,
                    OrderId = orderId,
                    StartDateUtc = processingDateUtc,
                    Status = DTO.Enums.FiberServiceWorkOrderStatus.ActivationNotStarted
                });

                deliveryModelInterface.SetFiberServiceActivationWorkOrderId(serviceId, workOrderId);

                if (service.Provider == ReadModel.Enums.FiberServiceProvider.Fastweb)
                {
                    CreateWorkOrderFastwebBulk(activationNumber);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }

            return workOrderId;
        }

        private void CreateWorkOrderFastwebBulk(int activationNumber)
        {
            string oloRequestId = GenerateOLOCode(activationNumber, isBulkRequest: true);

            var workOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                OrderCodeOLO = oloRequestId,
                Type = DTO.Enums.FiberServiceWorkOrderType.FastwebBulkProvisioning,
                FiberServiceId = serviceId,
                OrderId = orderId,
                StartDateUtc = processingDateUtc,
                Status = DTO.Enums.FiberServiceWorkOrderStatus.FastwebBulkProvisioningFiberServiceCreated
            });

            deliveryModelInterface.CreateFiberServiceFastwebBulkProvisioning(serviceId, oloRequestId, workOrderId);
        }

        private void SetWhsMigrationInitialState()
        {
            if (service.ActivatingMigrationId.HasValue) return;

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceActivatingMigration(serviceId, migrationData.MigrationId);
                deliveryModelInterface.UpdateFiberServiceWorkOrder(migrationData.WorkOrderId.Value, DTO.Enums.FiberServiceWorkOrderStatus.MigrationInWhsNotStarted, processingDateUtc, processingDateUtc);

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERACTIVATION_WHSMIGRATIONSTATEINITFAILURE, ex);
            }
        }

        private void StoreOperation(bool isProcessingFinished)
        {
            try
            {
                serviceOperationId = serviceOperationHelper.StoreOperation(serviceOperationId, workOrderId.Value, GetOperationEventType(), GetCurrentOperation(isProcessingFinished));
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONSTOREFAILURE, ex);
            }
        }

        private void StoreError(Exception error, MessageCode errorCode = null)
        {
            if (changeInternalStatusOnError)
            {
                try
                {
                    deliveryModelInterface.SetFiberServiceInternalStatus(serviceId, DTO.Enums.ServiceStatus.ActivatingError, processingDateUtc);
                }
                catch
                {
                    // just leave internal status as-is (NotActive)
                }
            }

            if (!workOrderId.HasValue) return;
            if (errorCode == null) errorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONFAILURE;

            try
            {
                DTO.Enums.FiberServiceEventType operationEventType = GetOperationEventType();
                ReadModel.FiberServiceOperation previousOperation = null;
                if (operationEventType == DTO.Enums.FiberServiceEventType.ActivationRequestFailed && isAutomaticExecution)
                {
                    previousOperation = GetPreviousOperation();
                }

                serviceOperationHelper.StoreOperation(serviceOperationId, workOrderId.Value, operationEventType, GetCurrentOperation(false, ProcessingErrorUtility.GetDescription(errorCode, error)), previousOperation);
            }
            catch
            {
                // we can't do anything in this case...
            }
        }

        private DTO.Enums.FiberServiceEventType GetOperationEventType() => provisioningOperation != null
            ? (setActivationStarted ? DTO.Enums.FiberServiceEventType.ActivationRequestSent : DTO.Enums.FiberServiceEventType.ActivationRequestNotSent)
            : DTO.Enums.FiberServiceEventType.ActivationRequestFailed;

        private DTO.FiberServiceOperation GetCurrentOperation(bool isSuccess, string details = null)
        {
            SoapPayloadSerializer operationPayloadSerializer = provisioningOperation?.PayloadSerializer;

            return new DTO.FiberServiceOperation
            {
                RequestDateUtc = processingDateUtc,
                RequestNotificationId = provisioningOperation?.Request?.ID_NOTIFICA,
                RequestNotificationDateUtc = processingDateUtc,
                RequestSuccess = provisioningOperation != null,
                RequestPayload = operationPayloadSerializer?.SerializeRequestToXml(provisioningOperation?.WrappedRequest),
                RequestContent = operationPayloadSerializer?.SerializePayloadToJson(provisioningOperation?.Request?.Payload),
                ResponseSuccess = Result?.IsProvisioningSuccess ?? false,
                ResponseReasonCode = Result?.ProvisioningResultCode,
                ResponseReasonMessage = Result?.ProvisioningResultMessage,
                ResponsePayload = operationPayloadSerializer?.SerializeResponseToXml(provisioningOperation?.WrappedResponse),
                ResponseContent = operationPayloadSerializer?.SerializePayloadToJson(provisioningOperation?.Response?.Payload),
                ProcessingSessionId = ParentWorkflow.Message.SessionID,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingManualExecution = !isAutomaticExecution,
                ProcessingAttempt = 1,
                ProcessingSuccess = isSuccess,
                ProcessingDetails = details
            };
        }

        private ReadModel.FiberServiceOperation GetPreviousOperation() => deliveryReadModelInterface.GetFiberServiceOperations(null, workOrderId.Value, null, null, "RequestDateUtc", "DESC")
            .Operations
            .FirstOrDefault(op => op.EventType == ReadModel.Enums.FiberServiceEventType.ActivationRequestSent
                || op.EventType == ReadModel.Enums.FiberServiceEventType.ActivationRequestFailed
                || op.EventType == ReadModel.Enums.FiberServiceEventType.ActivationRequestNotSent);

        private int GetAttemptNumber()
        {
            return deliveryReadModelInterface.GetFiberServiceWorkOrders(serviceId, DTO.Enums.FiberServiceWorkOrderType.Activation, null, null).Count + 1;
        }

        private string GenerateOLOCode(int activationNumber, bool isBulkRequest = false)
        {
            if (service.Provider == ReadModel.Enums.FiberServiceProvider.Fastweb && !isBulkRequest)
            {
                return activationNumber == 1
                    ? $"FW{orderId}TMP"
                    : $"FW{orderId}TMP{activationNumber}";
            }

            return activationNumber == 1
                ? $"{OpenFiberProvisioningConstants.OperatorCode}_{provisioningRequestParameters.OloOrderCodeIdPrefix}{orderId}"
                : $"{OpenFiberProvisioningConstants.OperatorCode}_{provisioningRequestParameters.OloOrderCodeIdPrefix}{orderId}_{activationNumber}";
        }

        private string GetNextNotificationId()
        {
            int requestNumber = workOrderId.HasValue
                ? deliveryReadModelInterface.GetFiberServiceOperations(null, workOrderId.Value, DTO.Enums.FiberServiceEventType.ActivationRequestSent, null).Count + 1
                : 1;

            return $"{workOrderCodeOLO}_STARTACTIVATION_{requestNumber}";
        }

        private void AddOperationServiceNote()
        {
            string content = isMigration ? OperationServiceNoteMigration : OperationServiceNoteStandard;

            try
            {
                deliveryModelInterface.InsertServiceNote(serviceId, content, Parameter.Operator);
            }
            catch
            {
                // it's not a very important operation so do nothing
            }
        }

        private void RequestRouterDelivery()
        {
            deliveryModelInterface.UpdateFiberServiceWorkOrder(routerDeliveryWorkOrder.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.RouterDeliveryAllowed, processingDateUtc);

            deliveryModelInterface.AddFiberServiceOperation(routerDeliveryWorkOrder.WorkOrderId, DTO.Enums.FiberServiceEventType.RouterDeliveryNeeded, new DTO.FiberServiceOperation
            {
                RequestDateUtc = DateTime.UtcNow,
                ProcessingSessionId = ParentWorkflow.Message.SessionID,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingAttempt = 1,
                ProcessingManualExecution = !isAutomaticExecution,
                ProcessingSuccess = true
            });
        }

        private void NotifyCustomer()
        {
            if (newContactData != null && newContactData.PhoneNumber != service.ContactPhoneNumber.ToString())
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberContactDataChangeToCustomer", new DTO.FiberContactDataChangeCustomerNotification
                {
                    ServiceId = serviceId
                });
            }
        }

        private void ReleaseProvisioningLock()
        {
            serviceProvisioningLock?.Release();
            migrationProvisioningLock?.Release();
        }

        public override void Reverse()
        {
            ReleaseProvisioningLock();
        }

        class ProvisioningParameters
        {
            public int ProfileId { get; set; }
            public string OFProfile { get; set; }
            public string[] MultiCos { get; set; }
            public string Pop { get; set; }
            public string Kit { get; set; }
            public int Svlan { get; set; }
            public int Cvlan { get; set; }
            public int Uvlan { get; set; }
        }

        class AssignedVlan
        {
            public bool IsNewAssignment { get; set; }
            public string Pop { get; set; }
            public string Kit { get; set; }
            public int Svlan { get; set; }
            public int Cvlan { get; set; }
        }

        class ProvisioningRequest
        {
            public string ID_NOTIFICA { get; set; }

            public object Payload { get; set; }
        }

        class ProvisioningResponse
        {
            public bool ESITO { get; set; }
            public string CODICE_MOTIVAZIONE { get; set; }
            public string MOTIVAZIONE { get; set; }

            public object Payload { get; set; }
        }

        class ProvisioningOperation
        {
            public ProvisioningRequest Request { get; set; }
            public ProvisioningResponse Response { get; set; }

            public object WrappedRequest { get; set; }
            public object WrappedResponse { get; set; }

            public SoapPayloadSerializer PayloadSerializer { get; set; }

            public bool IsSuccess => Response.ESITO;

            public void EnsureSuccess()
            {
                if (!IsSuccess)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPENFIBERREQUESTREJECTED.AddPar(Response.CODICE_MOTIVAZIONE ?? string.Empty, Response.MOTIVAZIONE ?? string.Empty));
                }
            }

            public ReadModel.FiberProvisioningOperationResult ToResult() => new ReadModel.FiberProvisioningOperationResult
            {
                IsProvisioningSuccess = IsSuccess,
                ProvisioningResultCode = Response.CODICE_MOTIVAZIONE,
                ProvisioningResultMessage = Response.MOTIVAZIONE
            };

            public static ProvisioningOperation Create(OpenFiberActivationSetupService.ActivationSetup_OpenStream_Req request, OpenFiberActivationSetupService.Response response, SoapPayloadSerializer serializer) => new ProvisioningOperation
            {
                Request = new ProvisioningRequest
                {
                    ID_NOTIFICA = request.ID_NOTIFICA,

                    Payload = request
                },
                Response = new ProvisioningResponse
                {
                    ESITO = response.ESITO == "0",
                    CODICE_MOTIVAZIONE = response.CODICE_MOTIVAZIONE,
                    MOTIVAZIONE = response.MOTIVAZIONE,

                    Payload = response
                },

                WrappedRequest = new OpenFiberActivationSetupService.OLO_ActivationSetup_OpenStreamRequest(request),
                WrappedResponse = new OpenFiberActivationSetupService.OLO_ActivationSetup_OpenStreamResponse(response),

                PayloadSerializer = serializer
            };

            public static ProvisioningOperation Create(OpenFiberRecipientMigrationService.Rec_MigrationSetup_Req_Type request, OpenFiberRecipientMigrationService.Rec_Response_Type response, SoapPayloadSerializer serializer) => new ProvisioningOperation
            {
                Request = new ProvisioningRequest
                {
                    ID_NOTIFICA = request.ID_NOTIFICA,

                    Payload = request
                },
                Response = new ProvisioningResponse
                {
                    ESITO = response.ESITO == OpenFiberRecipientMigrationService.enum_Response_ESITO.Item0,
                    CODICE_MOTIVAZIONE = response.CODICE_MOTIVAZIONE,
                    MOTIVAZIONE = response.MOTIVAZIONE,

                    Payload = response
                },

                WrappedRequest = new OpenFiberRecipientMigrationService.MigrationSetup_Request(request),
                WrappedResponse = new OpenFiberRecipientMigrationService.MigrationSetup_Response(response),

                PayloadSerializer = serializer
            };

            public static ProvisioningOperation EmptySuccess() => new ProvisioningOperation
            {
                Response = new ProvisioningResponse
                {
                    ESITO = true
                }
            };
        }

        public class ProvisioningRequestParameters
        {
            public string OloOrderCodeIdPrefix { get; set; }

            public string TechnicalContactFirstName { get; set; }
            public string TechnicalContactLastName { get; set; }
            public string TechnicalContactPhoneNumber { get; set; }
            public string TechnicalContactEmail { get; set; }
            public string OnFieldContactPhoneNumber { get; set; }

            public static ProvisioningRequestParameters Get(ReadModel.Enums.FiberServiceOrderCustomerType orderCustomerType)
            {
                ProvisioningRequestParameters reqParams;

                switch (orderCustomerType)
                {
                    case ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra:
                        reqParams = GetByTenantKey("PianetaFibra");
                        reqParams.OloOrderCodeIdPrefix = reqParams.OloOrderCodeIdPrefix ?? "PF";
                        break;

                    default:
                        reqParams = GetByTenantKey(null);
                        reqParams.OloOrderCodeIdPrefix = string.Empty;
                        break;
                }

                return reqParams;
            }

            private static ProvisioningRequestParameters GetByTenantKey(string tenantKey)
            {
                return new ProvisioningRequestParameters
                {
                    OloOrderCodeIdPrefix = GetConfigEntry(tenantKey, "Fiber.Provisioning.Common.OloOrderCode.IdPrefix"),
                    TechnicalContactFirstName = GetConfigEntry(tenantKey, "Fiber.Provisioning.Common.TechnicalContactData.FirstName"),
                    TechnicalContactLastName = GetConfigEntry(tenantKey, "Fiber.Provisioning.Common.TechnicalContactData.LastName"),
                    TechnicalContactPhoneNumber = GetConfigEntry(tenantKey, "Fiber.Provisioning.Common.TechnicalContactData.PhoneNumber"),
                    TechnicalContactEmail = GetConfigEntry(tenantKey, "Fiber.Provisioning.Common.TechnicalContactData.Email"),
                    OnFieldContactPhoneNumber = GetConfigEntry(tenantKey, "Fiber.Provisioning.Common.OnFieldContactData.PhoneNumber")
                };
            }

            private static string GetConfigEntry(string tenantKey, string entryKey)
            {
                if (!string.IsNullOrWhiteSpace(tenantKey))
                {
                    entryKey = $"{entryKey}.{tenantKey}";
                }

                return ConfigurationManager.AppSettings.Get(entryKey);
            }
        }
    }
}