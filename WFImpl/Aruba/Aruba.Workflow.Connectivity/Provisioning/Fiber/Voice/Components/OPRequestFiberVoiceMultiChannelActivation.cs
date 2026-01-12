using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPRequestFiberVoiceMultiChannelActivation : OperationBase<DTO.FiberServiceVoiceMultiChannelActivationRequest, ReadModel.FiberServiceVoiceMultiChannelRequestResult, NullWorkflowOperationValidator<DTO.FiberServiceVoiceMultiChannelActivationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPRequestFiberVoiceMultiChannelActivation(DTO.FiberServiceVoiceMultiChannelActivationRequest parameter) : base(parameter) { }

        private static readonly string OperationReasonMessage = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Voice.Activation.ReasonMessage") ?? "Requested by {0}";

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private ServiceProvisioningLock provisioningLock;

        private DateTime processingDateUtc;
        private int serviceId;
        private ReadModel.FiberService fiberService;
        private ReadModel.FiberServiceVoice voiceService;
        private List<ReadModel.FiberServiceAdditionalService> linkedServices;

        public override void Run()
        {
            Result = new ReadModel.FiberServiceVoiceMultiChannelRequestResult();

            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;
            serviceId = Parameter.ServiceId;

            try
            {
                provisioningLock.Set(serviceId);

                SetProvisioningContext();
                EnsureRequestAllowed();
                SetEnabled();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_MULTICHANNEL_OPERATIONFAILURE, ex);
            }
            finally
            {
                provisioningLock.Release();
            }
        }

        private void SetProvisioningContext()
        {
            fiberService = deliveryReadModelInterface.GetFiberService(serviceId);
            voiceService = deliveryReadModelInterface.GetFiberServiceVoice(serviceId);

            linkedServices = deliveryReadModelInterface.GetFiberServiceAdditionalServices(serviceId)
                .Where(srv => srv.AdditionalServiceType == FiberServiceAdditionalServiceType.Voice4ChannelExtension && srv.LinkedAdditionalServiceId == voiceService?.VoiceAdditionalServiceId && srv.ServiceStatus != ServiceStatuses.Deactivated)
                .ToList();
        }

        private void EnsureRequestAllowed()
        {
            if (fiberService.FiberServiceType == FiberServiceType.ProMiseXl)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_MULTICHANNEL_STATECHANGENOTALLOWED.AddPar(fiberService.FiberServiceTypeCode));
            }

            if (fiberService.ConnectivityStatus != ConnectivityServiceStatus.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_MULTICHANNEL_FIBERNOTACTIVE);
            }

            if (voiceService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_MULTICHANNEL_VOICENOTPRESENT);
            }

            if (voiceService.VoiceProfileId == (int)FiberServiceVoiceProfileId.Extended4Channels && linkedServices.Count > 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_MULTICHANNEL_ALREADYENABLED);
            }
        }

        private void SetEnabled()
        {
            var catalogResolver = new CatalogResolver(new COMM_ReadModelInterface(UserContext));
            ReadModel.Catalog catalog = catalogResolver.GetCatalog();

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceVoiceProfileId(voiceService.VoiceAdditionalServiceId, (int)DTO.Enums.FiberServiceVoiceProfileId.Extended4Channels);

                foreach (ReadModel.FiberServiceAdditionalService linkedService in linkedServices)
                {
                    deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(linkedService.AdditionalServiceId, DTO.Enums.ServiceStatus.Deactivated, deactivatedOnUtc: processingDateUtc);
                    deliveryModelInterface.SetFiberServiceAdditionalServiceAlwaysBillTo(linkedService.AdditionalServiceId, alwaysBillToDate: processingDateUtc.ToLocalTime().Date);
                }

                int linkedServiceId = deliveryModelInterface.CreateFiberServiceAdditionalService(
                    fiberServiceId: serviceId,
                    serviceType: DTO.Enums.FiberServiceAdditionalServiceType.Voice4ChannelExtension,
                    serviceStatus: DTO.Enums.ServiceStatus.Linked,
                    linkedAdditionalServiceId: voiceService.VoiceAdditionalServiceId
                );

                if (fiberService.PriceListCode != catalog.PriceList.PriceListCode)
                {
                    deliveryModelInterface.SetFiberServiceAdditionalServicePriceListCode(linkedServiceId, catalog.PriceList.PriceListCode);
                }

                deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(linkedServiceId, serviceStatus: DTO.Enums.ServiceStatus.Linked, activatedOnUtc: processingDateUtc);
                deliveryModelInterface.SetFiberServiceAdditionalServiceAlwaysBillFrom(linkedServiceId, alwaysBillFromDate: processingDateUtc.ToLocalTime().Date);

                // store operation:

                int workOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
                {
                    Type = DTO.Enums.FiberServiceWorkOrderType.VoiceModification,
                    FiberServiceId = serviceId,
                    OrderCodeOLO = $"V4CH_{linkedServiceId}A",
                    StartDateUtc = processingDateUtc,
                    EndDateUtc = processingDateUtc,
                    Status = DTO.Enums.FiberServiceWorkOrderStatus.VoiceModificationCompleted
                });

                deliveryModelInterface.AddFiberServiceOperation(workOrderId, DTO.Enums.FiberServiceEventType.Voice4ChannelsEnabled, new DTO.FiberServiceOperation
                {
                    RequestDateUtc = processingDateUtc,
                    RequestReasonMessage = string.Format(OperationReasonMessage, Parameter.Operator),
                    ProcessingSessionId = ParentWorkflow.Message.SessionID,
                    ProcessingMessageId = ParentWorkflow.Message.MessageId,
                    ProcessingAttempt = 1,
                    ProcessingManualExecution = true,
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

        public override void Reverse()
        {
            provisioningLock?.Release();
        }
    }
}