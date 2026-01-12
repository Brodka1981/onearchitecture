using Aruba.Business.ReadModel.CONNECTIVITY.MessageNet;
using Aruba.Interfaces.Connectivity.Egon;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPFiberServiceVoiceProvisioning : OperationBase<DTO.FiberServiceVoiceProvisioningRequest, ReadModel.FiberServiceVoiceProvisioningResponse, NullWorkflowOperationValidator<DTO.FiberServiceVoiceProvisioningRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private readonly TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private readonly TECHNO_COMM_ModelInterface technoCommModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        private readonly CUST_ReadModelInterface custReadModelInterface;
        private readonly CONNECTIVITY_ReadModelInterface connectivityReadModelInterface;
        private readonly COMM_ReadModelInterface commReadModelInterface;
        private readonly ServiceProvisioningLock provisioningLock;
        private readonly FiberVoiceProvisioningHelper fiberVoiceProvisioningHelper;
        private readonly FiberVoiceOrderHelper fiberVoiceOrderHelper;
        private readonly FiberVoiceProfileResolver fiberVoiceProfileResolver;
        private readonly IEgonServiceProvider egonServiceProvider;
        private readonly VoiceProvisioningContextFactory voiceProvisioningContextFactory;

        private const string OPOperatorName = nameof(OPFiberServiceVoiceProvisioning);

        private ReadModel.FiberServiceVoiceProvisioningResponseDetail currentResultDetail;
        private VoiceProvisioningContext context;

        public OPFiberServiceVoiceProvisioning(DTO.FiberServiceVoiceProvisioningRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            connectivityReadModelInterface = new CONNECTIVITY_ReadModelInterface(UserContext);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);
            fiberVoiceProvisioningHelper = new FiberVoiceProvisioningHelper(deliveryModelInterface, deliveryReadModelInterface);
            fiberVoiceOrderHelper = new FiberVoiceOrderHelper(deliveryReadModelInterface, commReadModelInterface, technoCommReadModelInterface,
                technoCustReadModelInterface, technoCommModelInterface, technoServReadModelInterface, custReadModelInterface);
            fiberVoiceProfileResolver = new FiberVoiceProfileResolver(deliveryReadModelInterface);

            egonServiceProvider = new EgonServiceProvider();

            voiceProvisioningContextFactory = new VoiceProvisioningContextFactory(deliveryModelInterface, deliveryReadModelInterface,
                technoCustReadModelInterface, fiberVoiceProvisioningHelper, fiberVoiceProfileResolver,
                egonServiceProvider);
        }

        public override void Run()
        {
            voiceProvisioningContextFactory.SetParentWorkflow(ParentWorkflow);

            Result = new ReadModel.FiberServiceVoiceProvisioningResponse();
            Result.Details = new List<ReadModel.FiberServiceVoiceProvisioningResponseDetail>();

            var voicesToProvision = deliveryReadModelInterface.GetFiberServiceVoicesProvisioning();

            foreach (var voiceProvision in voicesToProvision)
            {
                currentResultDetail = new ReadModel.FiberServiceVoiceProvisioningResponseDetail();
                Result.Details.Add(currentResultDetail);
                Result.Picked++;

                currentResultDetail.ServiceId = voiceProvision.ServiceId;
                currentResultDetail.ProvisioningType = voiceProvision.ProvisioningType;

                try
                {
                    context = voiceProvisioningContextFactory.CreateProvisioningContext(voiceProvision.ServiceId, voiceProvision.ProvisioningType);
                    currentResultDetail.VoiceId = context.FiberServiceVoice.VoiceAdditionalServiceId;
                    currentResultDetail.WorkOrderId = context.WorkOrder.WorkOrderId;

                    switch (voiceProvision.ProvisioningType)
                    {
                        case ReadModel.Enums.FiberServiceVoiceProvisioningType.FiberActivated:
                            ProcessFiberActivated();
                            break;

                        case ReadModel.Enums.FiberServiceVoiceProvisioningType.FiberMigration_VoiceProvisionReady:
                            ProcessFiberMigationVoiceProvisioningReady();
                            break;

                        case ReadModel.Enums.FiberServiceVoiceProvisioningType.VoiceActivating:
                            ProcessVoiceActivating();
                            break;

                        case ReadModel.Enums.FiberServiceVoiceProvisioningType.VoiceActivated:
                            ProcessVoiceActivated();
                            break;

                        case ReadModel.Enums.FiberServiceVoiceProvisioningType.VoiceToBeDeactivate:
                            ProcessVoiceDeactivation();
                            break;

                        case ReadModel.Enums.FiberServiceVoiceProvisioningType.VoiceDocumentValidation:
                            ProcessDocumentValidation();
                            break;

                        case ReadModel.Enums.FiberServiceVoiceProvisioningType.VoiceNPStatusChange:
                            ProcessNPStatusChange();
                            break;

                        case ReadModel.Enums.FiberServiceVoiceProvisioningType.VoiceManualActivation:
                            ProcessVoiceManualActivation();
                            break;
                    }

                    if (currentResultDetail.IsSkipped)
                    {
                        Result.Skipped++;
                    }
                    else if (currentResultDetail.IsSuccess)
                    {
                        Result.Processed++;
                    }
                    else
                    {
                        Result.InError++;
                    }
                }
                catch (WorkflowOperationException ex)
                {
                    Result.Failed++;
                    currentResultDetail.ProcessingFail = ex.ToString();
                }
                catch (Exception ex)
                {
                    Result.Failed++;
                    currentResultDetail.ProcessingFail = ex.ToString();
                }
                finally
                {
                    context = null;
                }
            }
        }

        #region Process

        private void ProcessFiberActivated()
        {
            var isProvisioningReady = context.FiberServiceVoice.VoiceServiceStatus == ReadModel.Enums.ServiceStatuses.ProvisioningReady
                && context.FiberServiceVoice.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.Waiting;
            var isActivating = context.FiberServiceVoice.VoiceServiceStatus == ReadModel.Enums.ServiceStatuses.Activating
                && context.FiberServiceVoice.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.Activating;

            if (context.IsVoiceFromCart)
            {
                var mnSendPrenotificationOperation = fiberVoiceProvisioningHelper.GetLatestOperation(context.WorkOrderId, ReadModel.Enums.FiberServiceEventType.VoiceMNPrenotificationSent);
                var mnSendExecutionOperation = fiberVoiceProvisioningHelper.GetLatestOperation(context.WorkOrderId, ReadModel.Enums.FiberServiceEventType.VoiceMNExecutionSent);

                if (!context.IsDataMigration && isProvisioningReady) // Caso 1, Caso 2
                {
                    deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                          DTO.Enums.FiberServiceVoiceProvisioningStatus.Activating,
                          DTO.Enums.ServiceStatus.Activating);

                    currentResultDetail.IsSuccess = true;
                }
                else if (context.IsDataMigration && context.IsVoiceMigration && isActivating
                    && mnSendPrenotificationOperation != null && mnSendExecutionOperation == null) // Caso 5
                {
                    var mnSendExecutionResult = context.IntegrationHelper.MNSendExecution(context.FiberServiceVoice.NumberPortabilityId);
                    if (!mnSendExecutionResult)
                    {
                        SetActivationError();
                        return;
                    }

                    currentResultDetail.IsSuccess = true;
                }
                else if (context.IsDataMigration && !context.IsVoiceMigration & isProvisioningReady) // Caso 6
                {
                    deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                          DTO.Enums.FiberServiceVoiceProvisioningStatus.Activating,
                          DTO.Enums.ServiceStatus.Activating);

                    currentResultDetail.IsSuccess = true;
                }
                else
                {
                    currentResultDetail.IsSkipped = true;
                }
            }
        }

        private void ProcessFiberMigationVoiceProvisioningReady() // Caso 5
        {
            var mnSendPrenotificationOperation = fiberVoiceProvisioningHelper.GetLatestOperation(context.WorkOrderId, ReadModel.Enums.FiberServiceEventType.VoiceMNPrenotificationSent);
            var npProcessStartedOperation = fiberVoiceProvisioningHelper.GetLatestOperation(context.WorkOrderId, ReadModel.Enums.FiberServiceEventType.VoiceNPProcessStarted);
            var npProcessCompletedOperation = fiberVoiceProvisioningHelper.GetLatestOperation(context.WorkOrderId, ReadModel.Enums.FiberServiceEventType.VoiceNPProcessCompleted);

            var fiberServiceActivationWorkOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(context.ServiceId, DTO.Enums.FiberServiceWorkOrderType.Activation);
            ReadModel.FiberServiceOperation activationAcceptedOperation = null;
            if (fiberServiceActivationWorkOrder != null)
            {
                activationAcceptedOperation = fiberVoiceProvisioningHelper.GetLatestOperation(fiberServiceActivationWorkOrder.WorkOrderId, ReadModel.Enums.FiberServiceEventType.ActivationAccepted);
            }

            if (npProcessStartedOperation == null)
            {
                var isActivated = HandleMNUserCreation(false);
                if (isActivated)
                {
                    deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                        DTO.Enums.FiberServiceVoiceProvisioningStatus.DocumentsValidating);

                    currentResultDetail.IsSuccess = true;
                }
            }
            else if (mnSendPrenotificationOperation == null
                && npProcessCompletedOperation == null
                && context.FiberServiceVoice.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.Activating
                && activationAcceptedOperation != null)
            {
                var prenotificationResult = context.IntegrationHelper.MNSendPrenotification(context.FiberServiceVoice.NumberPortabilityId,
                    fiberServiceActivationWorkOrder.OrderCodeWHS, context.FiberService.ActivationAppointmentDate);
                if (!prenotificationResult)
                {
                    SetActivationError();
                    return;
                }

                deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                      DTO.Enums.FiberServiceVoiceProvisioningStatus.Activating,
                      DTO.Enums.ServiceStatus.Activating);

                currentResultDetail.IsSuccess = true;
            }
            else
            {
                currentResultDetail.IsSkipped = true;
            }
        }

        private void ProcessVoiceActivating()
        {
            var npProcessStartedOperation = fiberVoiceProvisioningHelper.GetLatestOperation(context.WorkOrderId, ReadModel.Enums.FiberServiceEventType.VoiceNPProcessStarted);
            var npProcessCompletedOperation = fiberVoiceProvisioningHelper.GetLatestOperation(context.WorkOrderId, ReadModel.Enums.FiberServiceEventType.VoiceNPProcessCompleted);
            var mnSendExecutionOperation = fiberVoiceProvisioningHelper.GetLatestOperation(context.WorkOrderId, ReadModel.Enums.FiberServiceEventType.VoiceMNExecutionSent);

            if (context.IsVoiceFromCart)
            {
                if (!context.IsDataMigration && !context.IsVoiceMigration) // Caso 1
                {
                    var isActivated = HandleMNUserCreation(true);
                    if (isActivated)
                    {
                        SetActivationSuccess();
                        currentResultDetail.IsSuccess = true;
                    }
                }
                else if (!context.IsDataMigration && context.IsVoiceMigration) // Caso 2
                {
                    if (npProcessStartedOperation == null)
                    {
                        var isActivated = HandleMNUserCreation(false);
                        if (isActivated)
                        {
                            deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                                DTO.Enums.FiberServiceVoiceProvisioningStatus.DocumentsValidating);

                            currentResultDetail.IsSuccess = true;
                        }
                    }
                    else if (npProcessCompletedOperation != null)
                    {
                        var acsResult = context.IntegrationHelper.AcsCreateConfiguration(context.FiberService.OFServiceId,
                            context.MessageNetUriInfo.Cli, context.MNUri, context.MNUserId);
                        if (!acsResult)
                        {
                            SetActivationError();
                            return;
                        }

                        SetActivationSuccess();
                        currentResultDetail.IsSuccess = true;
                    }
                    else
                    {
                        currentResultDetail.IsSkipped = true;
                    }
                }
                else if (context.IsDataMigration && context.IsVoiceMigration) // Caso 5
                {
                    if (npProcessCompletedOperation != null && mnSendExecutionOperation != null)
                    {
                        var acsResult = context.IntegrationHelper.AcsCreateConfiguration(context.FiberService.OFServiceId,
                            context.MessageNetUriInfo.Cli, context.MNUri, context.MNUserId);
                        if (!acsResult)
                        {
                            SetActivationError();
                            return;
                        }

                        SetActivationSuccess();
                        currentResultDetail.IsSuccess = true;
                    }
                    else
                    {
                        currentResultDetail.IsSkipped = true;
                    }
                }
                else if (context.IsDataMigration && !context.IsVoiceMigration) // Caso 6
                {
                    var isActivated = HandleMNUserCreation(true);
                    if (isActivated)
                    {
                        SetActivationSuccess();
                        currentResultDetail.IsSuccess = true;
                    }
                }
            }
            else
            {
                if (context.MessageNetUserInfo == null) // Has to be created from Intranet
                {
                    currentResultDetail.ProcessingMessage = "Missing MessageNet user";
                    currentResultDetail.IsSkipped = true;
                    return;
                }

                if (!context.IsVoiceMigration) // Caso 3
                {
                    var isActivated = HandleMNUserCreation(true);
                    if (isActivated)
                    {
                        SetActivationSuccess();
                        currentResultDetail.IsSuccess = true;
                    }
                }
                else if (context.IsVoiceMigration) // Caso 4
                {
                    if (npProcessStartedOperation == null)
                    {
                        var isActivated = HandleMNUserCreation(false);
                        if (isActivated)
                        {
                            deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                                DTO.Enums.FiberServiceVoiceProvisioningStatus.DocumentsValidating);

                            currentResultDetail.IsSuccess = true;
                        }
                    }
                    else if (npProcessCompletedOperation != null)
                    {
                        var acsResult = context.IntegrationHelper.AcsCreateConfiguration(context.FiberService.OFServiceId,
                            context.MessageNetUriInfo.Cli, context.MNUri, context.MNUserId);

                        if (!acsResult)
                        {
                            SetActivationError();
                            return;
                        }

                        SetActivationSuccess();
                        currentResultDetail.IsSuccess = true;
                    }
                }
            }
        }

        private void ProcessVoiceActivated()
        {
            deliveryModelInterface.SetFiberServiceVoiceAssignedPhoneNumber(context.ServiceId, context.MessageNetUriInfo.Cli);

            HandleVoiceBilling();

            fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, context.WorkOrderId, string.Empty, true,
                DTO.Enums.FiberServiceEventType.VoiceActivated);

            deliveryModelInterface.SetFiberServiceWorkOrderFinalized(context.WorkOrderId, true);
            currentResultDetail.IsSuccess = true;
        }

        private void ProcessVoiceDeactivation()
        {
            var isDeactivating = context.FiberServiceVoice.VoiceServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeDeactivated;
            var isScheduleTimeReached = context.FiberServiceVoiceAdditionalService.DeactivationScheduledOnUtc <= DateTime.UtcNow;

            if (!isDeactivating || !isScheduleTimeReached)
            {
                currentResultDetail.IsSkipped = true;
                return;
            }

            deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                  DTO.Enums.FiberServiceVoiceProvisioningStatus.Deactivating,
                  DTO.Enums.ServiceStatus.Deactivating);

            fiberVoiceProvisioningHelper.ResetVoiceDocuments(context.ServiceId, "System", context.FiberServiceVoice);

            bool deleteUserResult = context.IntegrationHelper.MNDeleteUser(context.MNUserId);
            if (!deleteUserResult)
            {
                SetDeactivationError();
                return;
            }

            if (!context.FiberService.DeactivationRequestedOnUtc.HasValue) // if voice is being deactivated as a result of fiber deactivation, then fiber deactivation process will take care of deleting ACS configuration
            {
                bool acsDeleteResult = context.IntegrationHelper.AcsDeleteConfiguration(context.FiberService.OFServiceId);
                if (!acsDeleteResult)
                {
                    SetDeactivationError();
                    return;
                }
            }

            int? newVoiceAdditionalServiceId = context.FiberServiceVoice.VoiceAdditionalServiceId;
            if (!context.FiberService.DeactivationRequestedOnUtc.HasValue)
            {
                if (context.FiberService.VoiceIncluded)
                {
                    var fiberServiceTypes = deliveryReadModelInterface.GetFiberServiceTypes();
                    var fiberServiceType =
                        fiberServiceTypes.Single(type => type.Code == context.FiberService.FiberServiceTypeCode);
                    var voiceProfileId = fiberServiceType.InitialVoiceProfileId ??
                                         fiberVoiceProfileResolver.GetDefault().VoiceProfileId;

                    newVoiceAdditionalServiceId = deliveryModelInterface.CreateFiberServiceVoice(context.ServiceId,
                        DTO.Enums.ServiceStatus.ActivationNotStarted, context.ProcessingDateUtc,
                        DTO.Enums.FiberServiceVoiceActivationType.NewActivation, voiceProfileId,
                        null, null,
                        ReadModel.Enums.TypologyRequestedFrom.CustomerArea);

                    if (voiceProfileId == (int)ReadModel.Enums.FiberServiceVoiceProfileId.Extended4Channels)
                    {
                        var catalogResolver = new CatalogResolver(commReadModelInterface);
                        ReadModel.Catalog catalog = catalogResolver.GetCatalog();

                        int linkedServiceId = deliveryModelInterface.CreateFiberServiceAdditionalService(
                            fiberServiceId: context.ServiceId,
                            serviceType: DTO.Enums.FiberServiceAdditionalServiceType.Voice4ChannelExtension,
                            serviceStatus: DTO.Enums.ServiceStatus.Linked,
                            linkedAdditionalServiceId: newVoiceAdditionalServiceId
                        );

                        if (context.FiberService.PriceListCode != catalog.PriceList.PriceListCode)
                        {
                            deliveryModelInterface.SetFiberServiceAdditionalServicePriceListCode(linkedServiceId, catalog.PriceList.PriceListCode);
                        }

                        deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(linkedServiceId, serviceStatus: DTO.Enums.ServiceStatus.Linked, activatedOnUtc: context.ProcessingDateUtc);
                        deliveryModelInterface.SetFiberServiceAdditionalServiceAlwaysBillFrom(linkedServiceId, alwaysBillFromDate: context.ProcessingDateUtc.ToLocalTime().Date);
                    }
                }
                else
                {
                    newVoiceAdditionalServiceId = null;
                }
            }

            SetDeactivationSuccess();
            
            deliveryModelInterface.SetFiberServiceVoiceAdditionalService(context.ServiceId, newVoiceAdditionalServiceId);

            currentResultDetail.IsSuccess = true;
        }

        private void ProcessDocumentValidation()
        {
            var allModules = deliveryReadModelInterface.GetFiberServiceVoiceModules(context.ServiceId).Where(x => !x.IsReplaced);
            var mnNpDocuments = context.IntegrationHelper.MessageNetServiceProvider.GetPortabilityDocuments(context.MNUserId);

            foreach (var npDocument in mnNpDocuments.ResponseContent.Documents)
            {
                var module = allModules.FirstOrDefault(x => x.MessageNetDocumentId == npDocument.DocumentId);
                if (module == null) // Not returned if not validated yet
                {
                    continue;
                }

                if (npDocument.StatusCode == "da_validare") // Mock status, still not yet validated
                {
                    continue;
                }

                if (module.FileStatus != ReadModel.Enums.CustomerDocumentFileStatus.Inserted) // Already elaborated
                {
                    continue;
                }

                var isDocumentValid = npDocument.IsValid == "1";
                var rejectionReason = string.Empty;
                if (isDocumentValid)
                {
                    fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, context.WorkOrderId,
                        $"Document {module.MessageNetDocumentId} '{module.SourceFileName}' validated", true,
                        DTO.Enums.FiberServiceEventType.VoiceMNNPDocumentValidated);
                }
                else
                {
                    rejectionReason = npDocument.RejectedReason;

                    fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, context.WorkOrderId,
                        $"Document {module.MessageNetDocumentId} '{module.SourceFileName}' rejected with reason '{npDocument.RejectedReason}'", true,
                        DTO.Enums.FiberServiceEventType.VoiceMNNPDocumentRejected);
                }

                var moduleStatus = isDocumentValid
                    ? DTO.Enums.CustomerDocumentFileStatus.Valid
                    : DTO.Enums.CustomerDocumentFileStatus.Invalid;

                deliveryModelInterface.SetFiberServiceVoiceModuleStatus(module.ModuleId, moduleStatus, rejectionReason);
                module.FileStatus = (ReadModel.Enums.CustomerDocumentFileStatus)moduleStatus; // To align 'allModules' list
            }

            var isAnyModuleInvalid = allModules.Any(x => x.FileStatus == ReadModel.Enums.CustomerDocumentFileStatus.Invalid);
            if (isAnyModuleInvalid)
            {
                if (context.FiberServiceVoice.ProvisioningStatus != ReadModel.Enums.FiberServiceVoiceProvisioningStatus.DocumentsNotValid)
                {
                    SendCustomerNotification(DTO.Enums.FiberServiceEventType.VoiceMNNPDocumentRejected);
                }

                deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                    DTO.Enums.FiberServiceVoiceProvisioningStatus.DocumentsNotValid);
            }

            if (allModules.Any(x => string.IsNullOrEmpty(x.MessageNetDocumentId)))
            {
                UploadRemainingMNDocumentsPortability();
            }

            currentResultDetail.IsSuccess = true;
        }

        private void ProcessNPStatusChange()
        {
            if (string.IsNullOrEmpty(context.FiberServiceVoice.NumberPortabilityId))
            {
                currentResultDetail.IsSkipped = true;
                return;
            }

            var portabilityInfo = context.IntegrationHelper.MessageNetServiceProvider.GetPortabilityInfo(context.FiberServiceVoice.NumberPortabilityId);
            string errorDetails;
            if (!portabilityInfo.IsSucceeded(out errorDetails))
            {
                currentResultDetail.ProcessingMessage = errorDetails;
                currentResultDetail.IsSkipped = true;
                return;
            }

            if (context.FiberServiceVoice.VoiceServiceStatus == ReadModel.Enums.ServiceStatuses.Activating
                || context.FiberServiceVoice.VoiceServiceStatus == ReadModel.Enums.ServiceStatuses.ProvisioningReady)
            {
                var npProcessVerifiedOperation = fiberVoiceProvisioningHelper.GetLatestOperation(context.WorkOrderId, ReadModel.Enums.FiberServiceEventType.VoiceNPProcessVerified);
                var npProcessConfirmedOperation = fiberVoiceProvisioningHelper.GetLatestOperation(context.WorkOrderId, ReadModel.Enums.FiberServiceEventType.VoiceNPProcessConfirmed);
                var npProcessCompletedOperation = fiberVoiceProvisioningHelper.GetLatestOperation(context.WorkOrderId, ReadModel.Enums.FiberServiceEventType.VoiceNPProcessCompleted);
                var npProcessCancelledOperation = fiberVoiceProvisioningHelper.GetLatestOperation(context.WorkOrderId, ReadModel.Enums.FiberServiceEventType.VoiceNPProcessCompleted);

                var isNpNotVerified = portabilityInfo.ResponseContent.Status == "not_verified";
                var isNpVerified = portabilityInfo.ResponseContent.Status == "sent_ti"; // np_verificata (per 35/10)
                var isNpConfirmed = portabilityInfo.ResponseContent.Status == "confirmed_ti"; // np_confermata (per 35/10)
                var isNp82WaitingPrenotification = portabilityInfo.ResponseContent.Status == "82_waiting_prenotification"; // np_verificata (per 82/19)
                var isNp82WaitingExecution = portabilityInfo.ResponseContent.Status == "82_waiting_execution"; // np_confermata (per 82/19)
                var isNpCompleted = portabilityInfo.ResponseContent.Status == "active"; // np_attivata
                var isNpCancelled = portabilityInfo.ResponseContent.Status == "cancelled"; // np_annullata

                // On np_verified or 82_waiting_prenotification, status is changed below to activating
                if ((context.FiberServiceVoice.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.DocumentsValidating
                    || context.FiberServiceVoice.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.DocumentsNotValid)
                    && isNpNotVerified)
                {
                    deliveryModelInterface.SetFiberServiceVoiceModuleReplaced(context.ServiceId);

                    deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                        DTO.Enums.FiberServiceVoiceProvisioningStatus.DocumentsValid);
                }

                if ((isNpVerified || isNp82WaitingPrenotification) && npProcessVerifiedOperation == null)
                {
                    deliveryModelInterface.SetFiberServiceVoiceModuleReplaced(context.ServiceId);

                    fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, context.WorkOrderId, portabilityInfo.ResponseContent.Status, true,
                        DTO.Enums.FiberServiceEventType.VoiceNPProcessVerified);

                    deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                        DTO.Enums.FiberServiceVoiceProvisioningStatus.Activating,
                        DTO.Enums.ServiceStatus.Activating);

                    SendCustomerNotification(DTO.Enums.FiberServiceEventType.VoiceNPProcessVerified);
                }
                else if ((isNpConfirmed || isNp82WaitingExecution) && npProcessConfirmedOperation == null)
                {
                    fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, context.WorkOrderId, portabilityInfo.ResponseContent.Status, true,
                        DTO.Enums.FiberServiceEventType.VoiceNPProcessConfirmed);
                }
                else if (isNpCompleted && npProcessCompletedOperation == null)
                {
                    fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, context.WorkOrderId, string.Empty, true,
                        DTO.Enums.FiberServiceEventType.VoiceNPProcessCompleted);
                }
                else if (isNpCancelled && npProcessCancelledOperation == null)
                {
                    fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, context.WorkOrderId, string.Empty, true,
                        DTO.Enums.FiberServiceEventType.VoiceNPProcessCancelled);

                    deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                        DTO.Enums.FiberServiceVoiceProvisioningStatus.ActivationError);
                }
                else
                {
                    currentResultDetail.IsSkipped = true;
                    return;
                }
            }
            else if (context.FiberServiceVoice.VoiceServiceStatus == ReadModel.Enums.ServiceStatuses.Deactivating)
            {
                //var npProcessOutgoingCompletedOperation = fiberVoiceProvisioningHelper.GetLatestOperation(context.WorkOrderId, ReadModel.Enums.FiberServiceEventType.VoiceNPProcessCompleted); // TODO Stato
                //var isOutgoingCompleted = portabilityInfo.ResponseContent.Status == "rimodulata_ti"; // np_uscente_espletata // TODO Definire cosa torna

                //if (isOutgoingCompleted && npProcessOutgoingCompletedOperation == null)
                //{
                //    fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, context.WorkOrderId, string.Empty, true,
                //        DTO.Enums.FiberServiceEventType.VoiceNPProcessCompleted); // TODO Stato

                //    deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                //        DTO.Enums.FiberServiceVoiceProvisioningStatus.Waiting,
                //        DTO.Enums.ServiceStatus.Deactivated);
                //}
                //else
                //{
                //    currentResultDetail.IsSkipped = true;
                //    return;
                //}
            }
            else
            {
                currentResultDetail.IsSkipped = true;
                return;
            }

            currentResultDetail.IsSuccess = true;
        }

        private void ProcessVoiceManualActivation()
        {
            ProcessVoiceActivated();

            currentResultDetail.IsSuccess = true;
        }

        #endregion

        #region Helpers - MessageNet

        private bool HandleMNUserCreation(bool activateNewNumber)
        {
            var mnResult = CreateOrActivateMNUser(activateNewNumber);

            if (mnResult.IsSuccess)
            {
                if (mnResult.DidCreation)
                {
                    currentResultDetail.IsSuccess = true;
                }
                else if (mnResult.DidActivation)
                {
                    return true;
                }
            }
            else if (mnResult.IsSkipped)
            {
                currentResultDetail.IsSkipped = true;
            }
            else
            {
                SetActivationError(mnResult.CustomEventType, mnResult.CustomEventTypeParameters);
            }

            return false;
        }

        private CreateOrActivateMNUserResult CreateOrActivateMNUser(bool activateNewNumber)
        {
            if (context.MessageNetUserInfo == null)
            {
                string userId;
                var mnCreateUserResult = context.IntegrationHelper.MNCreateUser(context.CustomerInfoContactData, out userId);
                if (!mnCreateUserResult)
                {
                    return CreateOrActivateMNUserResult.Creation(false);
                }

                deliveryModelInterface.SetFiberServiceVoiceMessageNetUserId(context.ServiceId, userId, null);

                string documentId;
                var mnUploadDocumentResult = context.IntegrationHelper.MNUploadDocumentIdentity(userId,
                    context.FiberService.ServiceCustomerDocumentId.Value, out documentId);
                if (!mnUploadDocumentResult)
                {
                    return CreateOrActivateMNUserResult.Creation(false);
                }

                AllowIdentityDocumentConservation();

                return CreateOrActivateMNUserResult.Creation(true);
            }
            else if (HasMNIdentityDocumentValidated())
            {
                string uri;
                var activationResult = context.IntegrationHelper.MNActivateVoice(context.MNUserId,
                    context.FiberServiceVoiceProfile.MessageNetFlatId, out uri);
                if (!activationResult)
                {
                    return CreateOrActivateMNUserResult.Activation(false);
                }

                deliveryModelInterface.SetFiberServiceVoiceMessageNetUserId(context.ServiceId, context.MNUserId, uri);

                if (activateNewNumber)
                {
                    string number;
                    var activateNumberResult = context.IntegrationHelper.MNStartActivateNumberProcess(context.MNUserId,
                        uri, context.PhonePrefix,
                        context.FiberService.ActivationZipCode, context.FiberService.ActivationIstatCode,
                        $"{context.FiberService.ActivationAddress} {context.FiberService.ActivationAddressNumber}",
                        out number);

                    if (!activateNumberResult)
                    {
                        return CreateOrActivateMNUserResult.Activation(false);
                    }

                    deliveryModelInterface.SetFiberServiceVoiceAssignedPhoneNumber(context.ServiceId, number);

                    var acsResult = context.IntegrationHelper.AcsCreateConfiguration(context.FiberService.OFServiceId,
                        number, uri, context.MNUserId);
                    if (!acsResult)
                    {
                        return CreateOrActivateMNUserResult.Activation(false);
                    }
                }
                else
                {
                    string npId;
                    var npResult = context.IntegrationHelper.MNStartNumberPortabilityProcess(context.ServiceId,
                        context.CustomerInfoContactData, context.FiberService.ActivationIstatCode, uri, out npId);
                    if (!npResult)
                    {
                        return CreateOrActivateMNUserResult.Activation(false);
                    }

                    deliveryModelInterface.SetFiberServiceVoiceNumberPortabilityId(context.ServiceId, npId);

                    var uploadResult = UploadRemainingMNDocumentsPortability(npId);
                    if (!uploadResult)
                    {
                        return CreateOrActivateMNUserResult.Activation(false);
                    }
                }

                return CreateOrActivateMNUserResult.Activation(true, uri);
            }
            else if (HasMNIdentityDocumentNotValid())
            {
                fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, context.WorkOrderId,
                    $"Identity Document rejected", false,
                    DTO.Enums.FiberServiceEventType.VoiceMNDocumentRejected);

                var rejectedDocument = GetMNIdentityDocumentNotValid()
                    .OrderByDescending(x => x.Key)
                    .First();

                return CreateOrActivateMNUserResult.Activation(false)
                    .WithCustomEvent(DTO.Enums.FiberServiceEventType.VoiceMNDocumentRejected, new Dictionary<string, string>
                    {
                        { "userId", context.MNUserId },
                        { "documentId", rejectedDocument.Key },
                        { "reason", rejectedDocument.Value.StatusDescription },
                    });
            }
            else
            {
                return CreateOrActivateMNUserResult.Skipped();
            }
        }

        private IEnumerable<KeyValuePair<string, MNDocumentInfo>> GetMNIdentityDocuments()
        {
            return context.MessageNetUserInfo.Documents
                .Where(x => x.Value.Type == "ID" || x.Value.Type == "GUIDA");
        }

        private bool HasMNIdentityDocumentValidated()
        {
            return GetMNIdentityDocuments()
                .Any(x => x.Value.IsValid == "1");
        }

        private IEnumerable<KeyValuePair<string, MNDocumentInfo>> GetMNIdentityDocumentNotValid()
        {
            return GetMNIdentityDocuments()
                .Where(x => x.Value.Status == "non_valido");
        }

        private bool HasMNIdentityDocumentNotValid()
        {
            return GetMNIdentityDocumentNotValid()
                .Any();
        }

        private bool UploadRemainingMNDocumentsPortability(string npId = null)
        {
            var allModules = deliveryReadModelInterface.GetFiberServiceVoiceModules(context.ServiceId);
            var remainingModules = allModules.Where(x => x.MessageNetDocumentId == null);
            var anyModulesUploaded = false;

            foreach (var moduleToUpload in remainingModules)
            {
                string messageNetDocumentId;
                var uploadSuccess = context.IntegrationHelper.MNUploadDocumentPortability(context.MNUserId,
                    npId ?? context.FiberServiceVoice.NumberPortabilityId,
                    context.FiberServiceVoice.ServiceCustomerDocumentId.Value, moduleToUpload.FileId,
                    OPOperatorName, out messageNetDocumentId);
                if (!uploadSuccess)
                {
                    return false;
                }

                deliveryModelInterface.SetFiberServiceVoiceModuleMessageNetDocumentId(moduleToUpload.ModuleId, messageNetDocumentId);
                anyModulesUploaded = true;
            }

            if (anyModulesUploaded)
            {
                deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                    DTO.Enums.FiberServiceVoiceProvisioningStatus.DocumentsValidating);

                deliveryModelInterface.SetFiberServiceVoiceModuleReplaced(context.ServiceId);
            }

            return true;
        }

        #endregion

        #region Helpers

        private void AllowIdentityDocumentConservation()
        {
            if (!context.IsVoiceFromCart)
            {
                return;
            }

            deliveryModelInterface.SetCustomerDocumentConservation(context.FiberService.ServiceCustomerDocumentId.Value,
                DTO.Enums.CustomerDocumentConservationStatus.Ready, null, null,
                OPOperatorName, context.ProcessingDateUtc);
        }

        private void HandleVoiceBilling()
        {
            bool shouldCreateOrder = fiberVoiceOrderHelper.ShouldCreateOrder(context.FiberService, context.FiberServiceVoice);
            if (shouldCreateOrder)
            {
                var savedOrder = fiberVoiceOrderHelper.CreateOrder(context.FiberService, context.FiberOrderFactory, ClientIP);

                var initialVoiceRenewDate = context.FiberService.GetNextBillingCycleDate(1).Date; // voice activation order is valid also for the next billing cycle
                deliveryModelInterface.SetFiberServiceAdditionalServiceFirstBilling(context.FiberService.VoiceAdditionalServiceId.Value, initialVoiceRenewDate, savedOrder.OrderItemId);

                try
                {
                    fiberVoiceOrderHelper.TryPayOrder(context.FiberService, savedOrder.OrderId);
                }
                catch (Exception ex)
                {
                    currentResultDetail.ProcessingMessage = $"Unable to autopay order {savedOrder.OrderId}. {ex}";
                }
            }
            else
            {
                var nextRenewDate = context.FiberService.FirstOrderDate.Value.Date.AddMonths(context.FiberService.Duration);
                deliveryModelInterface.SetFiberServiceAdditionalServiceFirstBilling(context.FiberService.VoiceAdditionalServiceId.Value, nextRenewDate);
            }
        }

        private void SetActivationSuccess()
        {
            deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                DTO.Enums.FiberServiceVoiceProvisioningStatus.ActivationSuccess,
                DTO.Enums.ServiceStatus.Active);

            deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(context.FiberServiceVoice.VoiceAdditionalServiceId,
                DTO.Enums.ServiceStatus.Active, context.ProcessingDateUtc, null);

            deliveryModelInterface.UpdateFiberServiceWorkOrder(context.WorkOrderId,
                DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationCompleted,
                context.ProcessingDateUtc, context.ProcessingDateUtc, context.ProcessingDateUtc);

            SendCustomerNotification(DTO.Enums.FiberServiceEventType.VoiceActivated);
        }

        private void SetActivationError(DTO.Enums.FiberServiceEventType? eventType = null, Dictionary<string, string> parameters = null)
        {
            deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                DTO.Enums.FiberServiceVoiceProvisioningStatus.ActivationError);

            deliveryModelInterface.UpdateFiberServiceWorkOrder(context.WorkOrderId,
                DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationFailed,
                context.ProcessingDateUtc, context.ProcessingDateUtc);

            //deliveryModelInterface.SetFiberServiceWorkOrderFinalized(context.WorkOrderId, true);

            SendOperatorNotification(eventType ?? DTO.Enums.FiberServiceEventType.VoiceActivationFailed, parameters);
            currentResultDetail.IsSuccess = true;
        }

        private void SetDeactivationSuccess()
        {
            deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                DTO.Enums.FiberServiceVoiceProvisioningStatus.DeactivationSuccess,
                DTO.Enums.ServiceStatus.Deactivated);

            deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(context.FiberServiceVoice.VoiceAdditionalServiceId,
                DTO.Enums.ServiceStatus.Deactivated, context.ProcessingDateUtc,
                context.FiberServiceVoiceAdditionalService.DeactivationScheduledOnUtc,
                null);

            deliveryModelInterface.SetFiberServiceWorkOrderFinalized(context.WorkOrderId, true);
        }

        private void SetDeactivationError()
        {
            deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(context.ServiceId,
                  DTO.Enums.FiberServiceVoiceProvisioningStatus.DeactivationError,
                  DTO.Enums.ServiceStatus.DeactivatingError);

            //deliveryModelInterface.SetFiberServiceWorkOrderFinalized(context.WorkOrderId, true);

            SendOperatorNotification(DTO.Enums.FiberServiceEventType.VoiceDeactivationFailed);
            currentResultDetail.IsSuccess = true;
        }

        private void SendCustomerNotification(DTO.Enums.FiberServiceEventType eventType)
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberVoiceServiceEventToCustomer", new DTO.FiberVoiceServiceEventCustomerNotification
            {
                ServiceId = context.ServiceId,
                OrderId = context.FiberService.OrderID,
                EventType = eventType,
                EventId = Guid.NewGuid().ToString()
            });
        }

        private void SendOperatorNotification(DTO.Enums.FiberServiceEventType eventType, Dictionary<string, string> parameters = null)
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberVoiceServiceEventToOperator", new DTO.FiberVoiceServiceEventOperatorNotification
            {
                ServiceId = context.ServiceId,
                EventType = eventType,
                EventDate = context.ProcessingDateUtc,
                Parameters = parameters
            });
        }

        #endregion

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
