using Aruba.Business.ReadModel.CONNECTIVITY.MessageNet;
using Aruba.Interfaces.Connectivity.Egon;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Connectivity.Common;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common
{
    public class VoiceProvisioningContextFactory
    {
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private readonly FiberVoiceProvisioningHelper fiberVoiceProvisioningHelper;
        private readonly FiberVoiceProfileResolver fiberVoiceProfileResolver;
        private readonly IEgonServiceProvider egonServiceProvider;
        private IWorkflowBase parentWorkflow;

        public VoiceProvisioningContextFactory(DELIVERY_ModelInterface deliveryModelInterface,
            DELIVERY_ReadModelInterface deliveryReadModelInterface,
            TECHNO_CUST_ReadModelInterface technoCustReadModelInterface,
            FiberVoiceProvisioningHelper fiberVoiceProvisioningHelper,
            FiberVoiceProfileResolver fiberVoiceProfileResolver,
            IEgonServiceProvider egonServiceProvider)
        {
            this.deliveryModelInterface = deliveryModelInterface;
            this.deliveryReadModelInterface = deliveryReadModelInterface;
            this.technoCustReadModelInterface = technoCustReadModelInterface;
            this.fiberVoiceProvisioningHelper = fiberVoiceProvisioningHelper;
            this.fiberVoiceProfileResolver = fiberVoiceProfileResolver;
            this.egonServiceProvider = egonServiceProvider;
        }

        public void SetParentWorkflow(IWorkflowBase parentWorkflow)
        {
            this.parentWorkflow = parentWorkflow;
        }

        public VoiceProvisioningContext CreateProvisioningContext(int serviceId, ReadModel.Enums.FiberServiceVoiceProvisioningType provisioningType)
        {
            var fiberService = deliveryReadModelInterface.GetFiberService(serviceId);
            var fiberServiceVoice = deliveryReadModelInterface.GetFiberServiceVoice(serviceId);
            var fiberServiceVoiceAdditionalService = deliveryReadModelInterface.GetFiberServiceAdditionalServices(serviceId)
                .First(v => v.AdditionalServiceId == fiberServiceVoice.VoiceAdditionalServiceId);
            var fiberServiceVoiceProfile = fiberVoiceProfileResolver.GetProfileById(fiberServiceVoice.VoiceProfileId);

            var anagrafica = technoCustReadModelInterface.GetAnagraficaByLoginId(fiberService.LoginID);
            var anagraficaDetails = technoCustReadModelInterface.GetAnagraficaDetails(anagrafica.IDAnagrafica);

            var workOrder = EnsureWorkOrderCreated(fiberServiceVoiceAdditionalService, provisioningType);
            SetWorkOrderStatus(workOrder, provisioningType);

            EnsureIstatCodePresent(fiberService);
            var phonePrefix = deliveryReadModelInterface.GetCityPhonePrefixByIstatCode(fiberService.ActivationIstatCode);

            var integrationHelper = new IntegrationHelper(deliveryModelInterface, deliveryReadModelInterface, workOrder.WorkOrderId, parentWorkflow);

            MNUserInfoResult userInfo = null;
            if (!string.IsNullOrEmpty(fiberServiceVoice.MessageNetUserId))
            {
                var userInfoResult = integrationHelper.MessageNetServiceProvider.GetUserInfo(fiberServiceVoice.MessageNetUserId);
                if (userInfoResult.IsSuccess)
                {
                    userInfo = userInfoResult.ResponseContent;
                }
                else if (provisioningType == ReadModel.Enums.FiberServiceVoiceProvisioningType.VoiceToBeDeactivate && integrationHelper.IsMNUserNotFound(userInfoResult))
                {
                    // user already deleted
                    userInfo = null;
                }
                else
                {
                    throw new Exception($"Unable to retrieve information from MessageNet: {userInfoResult.ErrorDescription} (ErrorCode: {userInfoResult.ErrorCode} HttpCode: {(int)userInfoResult.ResponseStatus})");
                }
            }

            var fiberOrderFactory = FiberOrderFactory.ForService(fiberService.ServiceID, new COMM_ReadModelInterface(parentWorkflow.UserContext))
                .SetSalesArea(fiberService.FiberServiceOrderCustomerTypeId, new TECHNO_COMM_ReadModelInterface(parentWorkflow.UserContext))
                .SetCustomer(fiberService.CustomerID, anagraficaDetails);

            var context = new VoiceProvisioningContext(fiberService, fiberServiceVoiceAdditionalService, fiberServiceVoice, fiberServiceVoiceProfile,
                anagraficaDetails, workOrder, phonePrefix, userInfo, integrationHelper, fiberOrderFactory);

            return context;
        }

        private ReadModel.FiberServiceWorkOrder EnsureWorkOrderCreated(ReadModel.FiberServiceAdditionalService fiberServiceVoiceAdditionalService, ReadModel.Enums.FiberServiceVoiceProvisioningType provisioningType)
        {
            var processingDateUtc = DateTime.UtcNow;

            var workOrderType = provisioningType == ReadModel.Enums.FiberServiceVoiceProvisioningType.VoiceToBeDeactivate
                ? DTO.Enums.FiberServiceWorkOrderType.VoiceDeactivation
                : DTO.Enums.FiberServiceWorkOrderType.VoiceActivation;

            if (fiberServiceVoiceAdditionalService.PendingWorkOrderId.HasValue)
            {
                var workOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(fiberServiceVoiceAdditionalService.PendingWorkOrderId.Value);
                var shouldCreateWorkOrder = workOrder.Type != (ReadModel.Enums.FiberServiceWorkOrderType)workOrderType;

                if (!shouldCreateWorkOrder)
                {
                    return workOrder;
                }
            }

            var workOrderOrderCodeSuffix = workOrderType == DTO.Enums.FiberServiceWorkOrderType.VoiceActivation
                ? 'A'
                : 'D';

            var workOrderStatus = workOrderType == DTO.Enums.FiberServiceWorkOrderType.VoiceActivation
                ? DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationNotStarted
                : DTO.Enums.FiberServiceWorkOrderStatus.VoiceDeactivationNotStarted;

            var workOrderId = fiberVoiceProvisioningHelper.GetOrCreateVoiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                Type = workOrderType,
                FiberServiceId = fiberServiceVoiceAdditionalService.FiberServiceId,
                OrderId = null,
                OrderCodeOLO = $"Voice_{fiberServiceVoiceAdditionalService.AdditionalServiceId}{workOrderOrderCodeSuffix}",
                StartDateUtc = processingDateUtc,
                Status = workOrderStatus
            });

            if (workOrderType == DTO.Enums.FiberServiceWorkOrderType.VoiceActivation)
            {
                var workOrderIdToSet = fiberServiceVoiceAdditionalService.ServiceStatus == ReadModel.Enums.ServiceStatuses.Active
                    ? (int?)null // If active, WorkOrderId has already been blanked
                    : workOrderId;

                deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(fiberServiceVoiceAdditionalService.AdditionalServiceId,
                    (DTO.Enums.ServiceStatus)fiberServiceVoiceAdditionalService.ServiceStatus,
                    fiberServiceVoiceAdditionalService.ActivatedOnUtc,
                    workOrderIdToSet);
            }
            else
            {
                var workOrderIdToSet = fiberServiceVoiceAdditionalService.ServiceStatus == ReadModel.Enums.ServiceStatuses.Deactivated
                    ? (int?)null // If deactivated, WorkOrderId has already been blanked
                    : workOrderId;

                deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(fiberServiceVoiceAdditionalService.AdditionalServiceId,
                    (DTO.Enums.ServiceStatus)fiberServiceVoiceAdditionalService.ServiceStatus,
                    fiberServiceVoiceAdditionalService.DeactivatedOnUtc,
                    fiberServiceVoiceAdditionalService.DeactivationScheduledOnUtc,
                    workOrderIdToSet);
            }

            return deliveryReadModelInterface.GetFiberServiceWorkOrder(workOrderId);
        }

        private void SetWorkOrderStatus(ReadModel.FiberServiceWorkOrder workOrder, ReadModel.Enums.FiberServiceVoiceProvisioningType provisioningType)
        {
            DTO.Enums.FiberServiceWorkOrderStatus workOrderStatus;

            switch (provisioningType)
            {
                case ReadModel.Enums.FiberServiceVoiceProvisioningType.FiberActivated:
                case ReadModel.Enums.FiberServiceVoiceProvisioningType.FiberMigration_VoiceProvisionReady:
                case ReadModel.Enums.FiberServiceVoiceProvisioningType.VoiceActivating:
                case ReadModel.Enums.FiberServiceVoiceProvisioningType.VoiceActivated:
                case ReadModel.Enums.FiberServiceVoiceProvisioningType.VoiceDocumentValidation:
                case ReadModel.Enums.FiberServiceVoiceProvisioningType.VoiceManualActivation:
                    workOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationStarted;
                    break;

                case ReadModel.Enums.FiberServiceVoiceProvisioningType.VoiceToBeDeactivate:
                    workOrderStatus = DTO.Enums.FiberServiceWorkOrderStatus.VoiceDeactivationNotStarted;
                    break;

                case ReadModel.Enums.FiberServiceVoiceProvisioningType.VoiceNPStatusChange:
                    workOrderStatus = workOrder.Type == ReadModel.Enums.FiberServiceWorkOrderType.VoiceActivation
                        ? DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationStarted
                        : DTO.Enums.FiberServiceWorkOrderStatus.VoiceDeactivationStarted;
                    break;

                default:
                    workOrderStatus = workOrder.Type == ReadModel.Enums.FiberServiceWorkOrderType.VoiceActivation
                        ? DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationNotStarted
                        : DTO.Enums.FiberServiceWorkOrderStatus.VoiceDeactivationNotStarted;
                    break;
            }

            deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrder.WorkOrderId, workOrderStatus, DateTime.UtcNow);
            workOrder.Status = (ReadModel.Enums.FiberServiceWorkOrderStatus)workOrderStatus;
        }

        private void EnsureIstatCodePresent(ReadModel.FiberService fiberService)
        {
            if (string.IsNullOrEmpty(fiberService.ActivationIstatCode))
            {
                //Get istat code from EGON
                var normalizedAddresses = egonServiceProvider.GetNormalizedAddress(
                    city: fiberService.ActivationCity,
                    address: fiberService.ActivationAddress,
                    number: fiberService.ActivationAddressNumber,
                    zipCode: fiberService.ActivationZipCode,
                    provinceCode: fiberService.ActivationProvinceCode
                );

                var activationIstatCode = normalizedAddresses.FirstOrDefault()?.IstatCode;
                deliveryModelInterface.SetFiberServiceActivationIstatCode(fiberService.ServiceID, activationIstatCode);
                fiberService.ActivationIstatCode = activationIstatCode;
            }
        }
    }


}
