using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Olo2olo = Aruba.Interfaces.Connectivity.Olo2olo;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberProvisioningFinalizations : OperationBase<DTO.ProcessFiberProvisioningFinalizationsParameter, ReadModel.ProcessFiberProvisioningFinalizationsResult, NullWorkflowOperationValidator<DTO.ProcessFiberProvisioningFinalizationsParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberProvisioningFinalizations(DTO.ProcessFiberProvisioningFinalizationsParameter parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private TECHNO_SERV_ReadModelInterface servReadModelInterface;

        private Olo2oloProvisioningOperationHelper olo2oloProvisioningHelper;
        private Olo2olo.ApiClient olo2oloApiClient = new Olo2olo.ApiClient();
        private Lazy<List<ReadModel.FiberServiceTypeInfo>> fiberServiceTypesCache;
        private Lazy<List<ReadModel.FiberServiceDiscountVoucherCampaign>> fiberVoucherCampaignsCache;

        public override void Run()
        {
            Result = new ReadModel.ProcessFiberProvisioningFinalizationsResult
            {
                Details = new List<ReadModel.FiberProvisioningFinalizationProcessingResult>()
            };

            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            servReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            olo2oloProvisioningHelper = new Olo2oloProvisioningOperationHelper(deliveryReadModelInterface, deliveryModelInterface);
            fiberServiceTypesCache = new Lazy<List<ReadModel.FiberServiceTypeInfo>>(deliveryReadModelInterface.GetFiberServiceTypes);
            fiberVoucherCampaignsCache = new Lazy<List<ReadModel.FiberServiceDiscountVoucherCampaign>>(() => deliveryReadModelInterface.GetFiberServiceDiscountVoucherCampaigns());

            var finalizationResults = new List<FinalizationResult>();

            try
            {
                List<ReadModel.FiberServicePendingProvisioningFinalization> pendingFinalizations = deliveryReadModelInterface.GetFiberServicePendingProvisioningFinalizations();

                Result.ToProcess = pendingFinalizations.Count;

                foreach (ReadModel.FiberServicePendingProvisioningFinalization pendingFinalization in pendingFinalizations)
                {
                    bool canProcess = !finalizationResults.Any(processedFinalization => processedFinalization.ServiceId == pendingFinalization.ServiceId && !processedFinalization.State.IsCompleted);

                    FinalizationResult finalizationResult = canProcess ? ProcessFinalization(pendingFinalization) : new FinalizationResult(pendingFinalization.ServiceId, FinalizationState.BlockedByPrecedingFinalization);

                    finalizationResults.Add(finalizationResult);

                    ReadModel.FiberProvisioningFinalizationProcessingResult processingResult = finalizationResult.ToProcessingResult(pendingFinalization);
                    if (finalizationResult.State.IsFailed)
                    {
                        Result.Details.Insert(0, processingResult);
                    }
                    else
                    {
                        Result.Details.Add(processingResult);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_PROCESSINGFAILURE, ex);
            }
            finally
            {
                Result.Completed = finalizationResults.Count(result => result.State.IsCompleted);
                Result.Waiting = finalizationResults.Count(result => result.State.IsWaiting);
                Result.Failed = finalizationResults.Count(result => result.State.IsFailed);
            }

            if (finalizationResults.Any(result => result.State.IsFailed))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_PROCESSINGINCOMPLETE);
            }
        }

        private FinalizationResult ProcessFinalization(ReadModel.FiberServicePendingProvisioningFinalization finalizationInfo)
        {
            FinalizationState currentState;
            try
            {
                ReadModel.FiberServiceWorkOrder workOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(finalizationInfo.WorkOrderId);

                switch (workOrder.Status)
                {
                    case ReadModel.Enums.FiberServiceWorkOrderStatus.ActivationCompleted:
                        currentState = ProcessActivationCompletion(finalizationInfo, workOrder);
                        break;

                    case ReadModel.Enums.FiberServiceWorkOrderStatus.DeactivationCompleted:
                    case ReadModel.Enums.FiberServiceWorkOrderStatus.DeactivationFailed:
                        currentState = ProcessDeactivationCompletion(workOrder);
                        break;

                    default:
                        currentState = ProcessGenericFinalization(workOrder);
                        break;
                }
            }
            catch (WorkflowOperationException ex)
            {
                currentState = FinalizationState.Error.WithDetails(ex.MessageCode, ex.SystemException);
            }
            catch (Exception ex)
            {
                currentState = FinalizationState.Error.WithDetails(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_PROVISIONINGPROCESSINGFAILURE, ex);
            }

            return new FinalizationResult(finalizationInfo.ServiceId, currentState ?? FinalizationState.Unknown);
        }

        private FinalizationState ProcessActivationCompletion(ReadModel.FiberServicePendingProvisioningFinalization finalizationInfo, ReadModel.FiberServiceWorkOrder workOrder)
        {
            int serviceId = workOrder.GetServiceId();
            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId);

            bool? isRouterDeliveryCompleted = null; // null if router delivery not needed
            if (service.RouterTypeCode != null && service.RouterOFDeviceType == null)
            {
                isRouterDeliveryCompleted = ProcessRouterDelivery(service);
            }

            if (service.IsMise && !finalizationInfo.IsMiseProcessFinalized.HasValue && isRouterDeliveryCompleted != false)
            {
                StartMiseFinalizationProcess(service);
            }

            string assignedMigrationCode = service.MigrationCode;
            if (string.IsNullOrWhiteSpace(assignedMigrationCode))
            {
                assignedMigrationCode = AssignMigrationCode(workOrder, service);
            }

            if (string.IsNullOrWhiteSpace(assignedMigrationCode))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_MIGRATIONCODENOTASSIGNED);
            }

            if (isRouterDeliveryCompleted == false)
            {
                return FinalizationState.WaitingForRouterDelivery;
            }

            List<ReadModel.FiberServiceAdditionalService> additionalServices = deliveryReadModelInterface.GetFiberServiceAdditionalServices(serviceId).ToList();

            ReadModel.FiberServiceAdditionalService voiceAdditionalService = null;
            if (service.VoiceAdditionalServiceId.HasValue)
            {
                voiceAdditionalService = additionalServices.Single(additionalService => additionalService.AdditionalServiceId == service.VoiceAdditionalServiceId);
            }

            bool isVoiceMigration = service.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.Migration;
            if (voiceAdditionalService != null
                && voiceAdditionalService.ServiceStatus != ReadModel.Enums.ServiceStatuses.Active
                && voiceAdditionalService.ServiceStatus != ReadModel.Enums.ServiceStatuses.ActivationNotStarted
                && voiceAdditionalService.ServiceStatus != ReadModel.Enums.ServiceStatuses.ActivationCanceled
                && voiceAdditionalService.ServiceStatus != ReadModel.Enums.ServiceStatuses.ToBeDeactivated
                && voiceAdditionalService.ServiceStatus != ReadModel.Enums.ServiceStatuses.Deactivating
                && voiceAdditionalService.ServiceStatus != ReadModel.Enums.ServiceStatuses.Deactivated
                && voiceAdditionalService.ServiceStatus != ReadModel.Enums.ServiceStatuses.DeactivatingError)
            {
                return FinalizationState.WaitingForVoiceNumberPortability;
            }

            if (workOrder.IsRadiusProcessed != true)
            {
                return FinalizationState.WaitingForRadiusActivation;
            }

            if (workOrder.IsAcsProcessed != true)
            {
                return FinalizationState.WaitingForAcsActivation;
            }

            if (service.ConnectionType == ReadModel.Enums.FiberServiceConnectionType.OpenFiberPacPal && !EnsurePacPalOrderProcessed(service))
            {
                return FinalizationState.WaitingForOrderProcessingCompletion;
            }

            DateTime processingDateUtc = DateTime.UtcNow;

            ReadModel.FiberOrderInfo order = servReadModelInterface.GetFiberOrderInfo(workOrder.OrderId.Value);
            ReadModel.FiberServiceTypeInfo fiberServiceType = fiberServiceTypesCache.Value.Single(type => type.Type == service.FiberServiceType);
            string prefixedReferralCode = GetPrefixedReferralCode(serviceId);

            DateTime activationDate = !isVoiceMigration
                ? workOrder.CompletionDateUtc.Value.Date
                : DateTime.Today;

            DateTime expirationDate = activationDate.AddMonths(service.Duration);
            DateTime contractEndDate = activationDate.AddMonths(fiberServiceType.DefaultContractDurationMonths);

            if (!order.IsDelivered)
            {
                try
                {
                    technoCommModelInterface.BeginTransaction();

                    technoCommModelInterface.SetOrderEvaded(workOrder.OrderId.Value, activationDate, activationDate, expirationDate);
                    technoCommModelInterface.SetConnectivityOrderMigrationCode(workOrder.OrderId.Value, assignedMigrationCode);

                    technoCommModelInterface.CommitTransaction();
                }
                catch
                {
                    technoCommModelInterface.RollbackTransaction();
                    throw;
                }
            }

            List<ReadModel.FiberServiceAppliedDiscount> appliedDiscounts = deliveryReadModelInterface.GetFiberServiceAppliedDiscounts(serviceId).ToList();
            ReadModel.FiberServiceReferral referral = deliveryReadModelInterface.GetFiberServiceReferrals(referredServiceId: serviceId).SingleOrDefault();

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceActivated(serviceId, activationDate, expirationDate, processingDateUtc);
                deliveryModelInterface.SetFiberServiceContractEndDate(serviceId, contractEndDate);

                ProcessAdditionalServicesActivation(serviceId, additionalServices, activationDate, processingDateUtc);

                foreach (ReadModel.FiberServiceAppliedDiscount appliedDiscount in appliedDiscounts)
                {
                    if (appliedDiscount.IsCurrent)
                    {
                        DateTime discountStartDate = appliedDiscount.AppliedDuration > 0 ? activationDate : expirationDate;
                        DateTime? discountEndDate = FiberServiceBillingCycleUtility.GetAppliedDiscountEndDate(discountStartDate, appliedDiscount.ApplyDuration, service.Duration);

                        deliveryModelInterface.SetFiberServiceAppliedDiscount(serviceId, appliedDiscount.DiscountCode, appliedDiscount.AppliedDuration, isCurrent: true, startDate: discountStartDate, endDate: discountEndDate);
                    }
                    else if (appliedDiscount.AppliedDuration > 0)
                    {
                        deliveryModelInterface.SetFiberServiceAppliedDiscountValidity(appliedDiscount.AppliedDiscountId, isCurrent: false, startDate: activationDate, endDate: expirationDate);
                    }
                }

                if (!service.IsMise)
                {
                    // non-MISE documents can be immediately marked as active
                    deliveryModelInterface.SetCustomerDocumentForServiceActive(serviceId, DTO.Enums.ServiceType.Fiber, true);
                }

                if (prefixedReferralCode != null)
                {
                    deliveryModelInterface.SetFiberServiceReferralCode(serviceId, prefixedReferralCode);
                }

                if (referral != null)
                {
                    deliveryModelInterface.SetFiberServiceReferralEffective(referral.ReferralId, isEffective: true, effectiveOnUtc: processingDateUtc);
                }

                deliveryModelInterface.SetFiberServiceWorkOrderFinalized(workOrder.WorkOrderId, true);

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }

            if (referral != null)
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberReferralEvent", new DTO.FiberReferralEventNotification
                {
                    ReferredServiceId = serviceId
                });
            }

            // in case of voice migration it's possible that MISE process will be completed (attachment B will be uploaded and validated) before voice is activated (and therefore before the whole fiber service is marked as active)
            // in such case we want to notify customer that it's possible to pay the activation order right after service is marked as active
            if (service.IsMise && isVoiceMigration && finalizationInfo.IsMiseProcessFinalized == false)
            {
                NotifyMiseFinalizationProcessServiceActivated(service);
            }

             return FinalizationState.ActivationFinalizationCompleted;
        }

        private void ProcessAdditionalServicesActivation(int fiberServiceId, List<ReadModel.FiberServiceAdditionalService> additionalServices, DateTime activationDate, DateTime processingDateUtc)
        {
            List<ReadModel.FiberServiceAdditionalService> servicesToSetActive = additionalServices
                .Where(service => service.AdditionalServiceType != ReadModel.Enums.FiberServiceAdditionalServiceType.Voice
                    && service.AdditionalServiceType != ReadModel.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus
                    && service.AdditionalServiceType != ReadModel.Enums.FiberServiceAdditionalServiceType.YoloHomeAssistance
                    && service.ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeActivated)
                .ToList();

            foreach (ReadModel.FiberServiceAdditionalService service in servicesToSetActive)
            {
                deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(service.AdditionalServiceId, DTO.Enums.ServiceStatus.Active, activationDate, null);
            }

            ReadModel.FiberServiceAdditionalService yoloCyberSecurityToActivate = additionalServices.SingleOrDefault(service => service.AdditionalServiceType == ReadModel.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus && service.ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeActivated);
            ReadModel.FiberServiceAdditionalService yoloHomeAssistanceToActivate = additionalServices.SingleOrDefault(service => service.AdditionalServiceType == ReadModel.Enums.FiberServiceAdditionalServiceType.YoloHomeAssistance && service.ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeActivated);

            if (yoloCyberSecurityToActivate != null || yoloHomeAssistanceToActivate != null)
            {
                var provisioningAgent = new Yolo.YoloProvisioningAgent(deliveryModelInterface);

                if (yoloCyberSecurityToActivate != null)
                {
                    provisioningAgent.StartCyberSecurityActivation(fiberServiceId, yoloCyberSecurityToActivate.AdditionalServiceId, startDate: DateTime.Today, requestedOnUtc: processingDateUtc);
                }

                if (yoloHomeAssistanceToActivate != null)
                {
                    provisioningAgent.StartHomeAssistanceActivation(fiberServiceId, yoloHomeAssistanceToActivate.AdditionalServiceId, startDate: DateTime.Today, requestedOnUtc: processingDateUtc);
                }
            }
        }

        private FinalizationState ProcessDeactivationCompletion(ReadModel.FiberServiceWorkOrder workOrder)
        {
            int serviceId = workOrder.GetServiceId();

            if (workOrder.IsRadiusProcessed != true)
            {
                return FinalizationState.WaitingForRadiusDeactivation;
            }

            if (workOrder.IsAcsProcessed != true)
            {
                return FinalizationState.WaitingForAcsDeactivation;
            }

            ReadModel.FiberAutoRenewInfo autoRenewInfo = servReadModelInterface.GetFiberInfoAutoRenew(serviceId);
            if (autoRenewInfo?.Enabled == true)
            {
                return FinalizationState.WaitingForAutoPayDeviceRemoval;
            }

            var provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);
            provisioningLock.Set(serviceId);

            workOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(workOrder.WorkOrderId); // refresh data after acquiring lock
            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId);
            DateTime processingDateUtc = DateTime.UtcNow;

            try
            {
                deliveryModelInterface.BeginTransaction();

                if (workOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.DeactivationCompleted)
                {
                    deliveryModelInterface.SetFiberServiceDeactivated(serviceId, DTO.Enums.ServiceStatus.Deactivated, service.DeactivationRequestedOnUtc, DateTime.Today, processingDateUtc);
                }

                // if for some reason pending suspension and deactivation flags were not cleared when starting deactivation, then we should clear them right now
                deliveryModelInterface.SetFiberServiceAutoSuspensionRequest(serviceId, false);
                deliveryModelInterface.SetFiberServiceAutoDeactivationRequest(serviceId, false);
                deliveryModelInterface.SetFiberServicePendingDeactivation(serviceId, false);

                // external provider IDs (Resource ID and Service ID) are not cleared to allow deactivated fibers to be still searchable
                // however both are marked as dismissed so that fiber can be correctly migrated-in again in the future (provider IDs does not change in this case) 
                deliveryModelInterface.SetFiberServiceExternalIdsDismissed(serviceId, true);

                deliveryModelInterface.SetFiberServiceWorkOrderFinalized(workOrder.WorkOrderId, true);

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
            finally
            {
                provisioningLock.Release();
            }

            return FinalizationState.DeactivationFinalizationCompleted;
        }

        private FinalizationState ProcessGenericFinalization(ReadModel.FiberServiceWorkOrder workOrder)
        {
            deliveryModelInterface.SetFiberServiceWorkOrderFinalized(workOrder.WorkOrderId, true);

            return FinalizationState.GenericFinalizationCompleted;
        }

        private string AssignMigrationCode(ReadModel.FiberServiceWorkOrder workOrder, ReadModel.FiberService service)
        {
            string assignedMigrationCode = null;

            MessageCode provisioningErrorCode = null;
            Exception provisioningException = null;
            Olo2olo.ApiResult<string> provisioningResult = null;
            try
            {
                provisioningResult = olo2oloApiClient.CreateMigrationCode(service.OFResourceId, service.CosCode);
                provisioningResult.EnsureSuccess();

                deliveryModelInterface.SetFiberServiceMigrationCode(service.ServiceID, provisioningResult.ResultData);
                assignedMigrationCode = provisioningResult.ResultData;
            }
            catch (WorkflowOperationException ex)
            {
                provisioningErrorCode = ex.MessageCode;
                provisioningException = ex.SystemException;

                throw;
            }
            catch (Exception ex)
            {
                provisioningErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_MIGRATIONCODEASSIGNMENTFAILURE;
                provisioningException = ex;

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_MIGRATIONCODEASSIGNMENTFAILURE, ex);
            }
            finally
            {
                olo2oloProvisioningHelper.StoreOperation(new Olo2oloProvisioningOperation
                {
                    WorkOrderId = workOrder.WorkOrderId,
                    SuccessEventType = DTO.Enums.FiberServiceEventType.MigrationCodeAssigned,
                    FailureEventType = DTO.Enums.FiberServiceEventType.MigrationCodeAssignFailed,
                    IsAutomaticExecution = true,
                    IsEffective = true,
                    ProvisioningDateUtc = DateTime.UtcNow,
                    ProvisioningResult = provisioningResult,
                    ProvisioningRequest = ParentWorkflow.Message,
                    ProvisioningErrorCode = provisioningErrorCode,
                    ProvisioningException = provisioningException
                });
            }

            return assignedMigrationCode;
        }

        private string AssignReferralCode(int serviceId)
        {
            bool isAssigned = false;

            string referralCode;
            try
            {
                deliveryModelInterface.BeginTransaction();

                referralCode = deliveryModelInterface.GetFiberServiceReferralCodeToAssign();
                if (referralCode != null)
                {
                    isAssigned = deliveryModelInterface.SetFiberServiceReferralCodeAssigned(referralCode, serviceId);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_REFERRALCODEASSIGNMENTFAILURE, ex);
            }

            if (referralCode == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_REFERRALCODEUNAVAILABLE);
            }

            if (!isAssigned)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_REFERRALCODEALREADYTAKEN.AddPar(referralCode));
            }

            return referralCode;
        }

        private string GetPrefixedReferralCode(int serviceId)
        {
            ReadModel.FiberServiceDiscountVoucherCampaign referralCampaign = fiberVoucherCampaignsCache.Value.OrderByDescending(campaign => campaign.CampaignId).FirstOrDefault(campaign => campaign.IsReferral && !string.IsNullOrWhiteSpace(campaign.VoucherCodePrefix));
            if (referralCampaign == null) return null;

            string referralCode = deliveryReadModelInterface.GetFiberServiceReferralCodeAssigned(serviceId);
            if (referralCode == null)
            {
                referralCode = AssignReferralCode(serviceId);
            }

            return referralCampaign.VoucherCodePrefix + referralCode;
        }

        private void StartMiseFinalizationProcess(ReadModel.FiberService service)
        {
            string operatorName = "system";

            if (!service.ServiceCustomerDocumentId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_CUSTOMERDOCUMENTNOTASSIGNED);
            }

            ReadModel.CustomerDocumentValidityInfo miseDocument = deliveryReadModelInterface.GetCustomerDocumentValidityInfo(service.ServiceCustomerDocumentId.Value);

            if (miseDocument == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_CUSTOMERDOCUMENTNOTFOUND);
            }

            try
            {
                DateTime processingDateTime = DateTime.UtcNow;
                deliveryModelInterface.BeginTransaction();

                if (miseDocument.MiseStatus != ReadModel.Enums.CustomerDocumentMISEStatus.ProcessCompleted && miseDocument.MiseStatus != ReadModel.Enums.CustomerDocumentMISEStatus.ProcessingLastDocuments)
                {
                    // if MISE process is not yet completed then wait for attachment B
                    deliveryModelInterface.UpdateCustomerDocumentMISEStatus(miseDocument.CustomerDocumentId, DTO.Enums.CustomerDocumentMISEStatus.WaitingForLastDocuments, operatorName, processingDateTime);
                    deliveryModelInterface.UpdateCustomerDocumentStatus(miseDocument.CustomerDocumentId, DTO.Enums.CustomerDocumentValidationStatus.Incomplete, operatorName, processingDateTime);
                }

                deliveryModelInterface.SetFiberServiceMiseProcessFinalized(service.ServiceID, false); // mark MISE finalization processing as pending

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }

            // enqueue initial MISE finalization attempt (further attempts will be performed on a daily routine by a scheduler)

            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFProcessFiberMiseFinalizations", new DTO.ProcessFiberMiseFinalizationsParameter
            {
                ServiceId = service.ServiceID
            });
        }

        private void NotifyMiseFinalizationProcessServiceActivated(ReadModel.FiberService service)
        {
            if (!service.ServiceCustomerDocumentId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_CUSTOMERDOCUMENTNOTASSIGNED);
            }

            ReadModel.CustomerDocumentValidityInfo miseDocument = deliveryReadModelInterface.GetCustomerDocumentValidityInfo(service.ServiceCustomerDocumentId.Value);

            if (miseDocument == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FINALIZATIONPROCESSING_CUSTOMERDOCUMENTNOTFOUND);
            }

            if (miseDocument.MiseStatus == ReadModel.Enums.CustomerDocumentMISEStatus.ProcessCompleted)
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFProcessFiberMiseFinalizations", new DTO.ProcessFiberMiseFinalizationsParameter
                {
                    ServiceId = service.ServiceID
                });
            }
        }

        private bool ProcessRouterDelivery(ReadModel.FiberService service)
        {
            ReadModel.FiberServiceWorkOrder routerDeliveryWorkOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(service.ServiceID, DTO.Enums.FiberServiceWorkOrderType.RouterDelivery);

            if (routerDeliveryWorkOrder?.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterDeliveryNotAllowed)
            {
                try
                {
                    deliveryModelInterface.BeginTransaction();

                    deliveryModelInterface.UpdateFiberServiceWorkOrder(routerDeliveryWorkOrder.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.RouterDeliveryAllowed, DateTime.UtcNow);

                    deliveryModelInterface.AddFiberServiceOperation(routerDeliveryWorkOrder.WorkOrderId, DTO.Enums.FiberServiceEventType.RouterDeliveryNeeded, new DTO.FiberServiceOperation
                    {
                        RequestDateUtc = DateTime.UtcNow,
                        ProcessingSessionId = ParentWorkflow.Message.SessionID,
                        ProcessingMessageId = ParentWorkflow.Message.MessageId,
                        ProcessingAttempt = 1,
                        ProcessingManualExecution = false,
                        ProcessingSuccess = true
                    });

                    deliveryModelInterface.CommitTransaction();
                }
                catch
                {
                    deliveryModelInterface.RollbackTransaction();
                    throw;
                }
            }

            return routerDeliveryWorkOrder == null
                || routerDeliveryWorkOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterDeliveryCompleted
                || routerDeliveryWorkOrder.Status == ReadModel.Enums.FiberServiceWorkOrderStatus.RouterDeliveryCanceled;
        }

        private bool EnsurePacPalOrderProcessed(ReadModel.FiberService service)
        {
            ReadModel.ServiceOrderProcessingInfo activationOrderProcessingInfo = deliveryReadModelInterface.GetServiceOrderProcessingInfo(service.ServiceID, service.FirstOrderId.Value);
            if (activationOrderProcessingInfo == null)
            {
                deliveryModelInterface.AddServiceOrdersToProcess(new DTO.ServiceOrderToProcess { OrderId = service.FirstOrderId.Value, ServiceId = service.ServiceID });
            }

            return activationOrderProcessingInfo?.IsCompleted == true;
        }

        public override void Reverse()
        {
        }

        private class FinalizationResult
        {
            public int ServiceId { get; }
            public FinalizationState State { get; }

            public FinalizationResult(int serviceId, FinalizationState state)
            {
                ServiceId = serviceId;
                State = state;
            }

            public ReadModel.FiberProvisioningFinalizationProcessingResult ToProcessingResult(ReadModel.FiberServicePendingProvisioningFinalization finalizationInfo) => new ReadModel.FiberProvisioningFinalizationProcessingResult
            {
                WorkOrderCodeOLO = finalizationInfo.WorkOrderCodeOLO,
                ServiceId = finalizationInfo.ServiceId,
                OrderId = finalizationInfo.OrderId,
                OFResourceId = finalizationInfo.OFResourceId,

                State = State.Description,
                Details = State.Details
            };
        }

        private class FinalizationState
        {
            public static readonly FinalizationState Unknown = Generic(nameof(Unknown).ToUpperInvariant());
            public static readonly FinalizationState Error = Generic(nameof(Error).ToUpperInvariant());

            public static readonly FinalizationState GenericFinalizationCompleted = Completed(nameof(GenericFinalizationCompleted));
            public static readonly FinalizationState ActivationFinalizationCompleted = Completed(nameof(ActivationFinalizationCompleted));
            public static readonly FinalizationState DeactivationFinalizationCompleted = Completed(nameof(DeactivationFinalizationCompleted));
            public static readonly FinalizationState WaitingForVoiceNumberPortability = Waiting(nameof(WaitingForVoiceNumberPortability));
            public static readonly FinalizationState BlockedByPrecedingFinalization = Waiting(nameof(BlockedByPrecedingFinalization));
            public static readonly FinalizationState WaitingForRadiusActivation = Waiting(nameof(WaitingForRadiusActivation));
            public static readonly FinalizationState WaitingForRadiusDeactivation = Waiting(nameof(WaitingForRadiusDeactivation));
            public static readonly FinalizationState WaitingForAcsActivation = Waiting(nameof(WaitingForAcsActivation));
            public static readonly FinalizationState WaitingForAcsDeactivation = Waiting(nameof(WaitingForAcsDeactivation));
            public static readonly FinalizationState WaitingForAutoPayDeviceRemoval = Waiting(nameof(WaitingForAutoPayDeviceRemoval));
            public static readonly FinalizationState WaitingForRouterDelivery = Waiting(nameof(WaitingForRouterDelivery));
            public static readonly FinalizationState WaitingForOrderProcessingCompletion = Waiting(nameof(WaitingForOrderProcessingCompletion));

            public string Description { get; private set; }
            public string Details { get; private set; }
            public bool IsCompleted { get; private set; }
            public bool IsWaiting { get; private set; }
            public bool IsFailed => !IsCompleted && !IsWaiting;

            private static FinalizationState Completed(string description) => new FinalizationState
            {
                Description = description,
                IsCompleted = true
            };

            private static FinalizationState Waiting(string description) => new FinalizationState
            {
                Description = description,
                IsWaiting = true
            };

            private static FinalizationState Generic(string description) => new FinalizationState { Description = description };

            public FinalizationState WithDetails(string details) => new FinalizationState
            {
                Description = Description,
                IsCompleted = IsCompleted,
                IsWaiting = IsWaiting,
                Details = details
            };

            public FinalizationState WithDetails(MessageCode errorCode, Exception exception) => WithDetails(ProcessingErrorUtility.GetDescription(errorCode, exception));
        }
    }
}