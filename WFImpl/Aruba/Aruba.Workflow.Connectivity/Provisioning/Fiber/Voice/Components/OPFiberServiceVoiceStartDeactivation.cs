using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common;
using System;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPFiberServiceVoiceStartDeactivation : OperationBase<DTO.FiberServiceVoiceStartDeactivationRequest, ReadModel.FiberServiceVoiceStartDeactivationResult, NullWorkflowOperationValidator<DTO.FiberServiceVoiceStartDeactivationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private static readonly string OperationReasonMessage = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.Voice.Deactivation.ReasonMessage") ?? "Requested by {0}";

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly ServiceProvisioningLock provisioningLock;
        private readonly FiberVoiceProvisioningHelper fiberVoiceProvisioningHelper;

        private DateTime processingDateUtc;
        private ReadModel.FiberService service;
        private ReadModel.FiberServiceVoice voice;
        private int workOrderId;
        private DateTime deactivationDay;

        public OPFiberServiceVoiceStartDeactivation(DTO.FiberServiceVoiceStartDeactivationRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);
            fiberVoiceProvisioningHelper = new FiberVoiceProvisioningHelper(deliveryModelInterface, deliveryReadModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceVoiceStartDeactivationResult();

            processingDateUtc = DateTime.UtcNow;

            service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
            voice = deliveryReadModelInterface.GetFiberServiceVoice(Parameter.ServiceId);

            workOrderId = fiberVoiceProvisioningHelper.GetOrCreateVoiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                Type = DTO.Enums.FiberServiceWorkOrderType.VoiceDeactivation,
                FiberServiceId = Parameter.ServiceId,
                OrderId = null,
                OrderCodeOLO = $"Voice_{service.VoiceAdditionalServiceId}D",
                StartDateUtc = processingDateUtc,
                Status = DTO.Enums.FiberServiceWorkOrderStatus.VoiceDeactivationNotStarted
            });

            StartDeactivation();
        }

        private void StartDeactivation()
        {
            try
            {
                provisioningLock.Set(Parameter.ServiceId);

                SaveRequest();

                fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, workOrderId, string.Format(OperationReasonMessage, Parameter.OperatorName), true, DTO.Enums.FiberServiceEventType.VoiceDeactivationRequested);
            }
            catch (WorkflowOperationException ex)
            {
                fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, workOrderId, "Error while processing the request", false, DTO.Enums.FiberServiceEventType.VoiceDeactivationFailed, ex, ex.Message);
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_REQUESTSAVEFAILURE.AddPar("Fonia"), ex);

                throw;
            }
            catch (Exception ex)
            {
                fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, workOrderId, "Generic error while processing the request", false, DTO.Enums.FiberServiceEventType.VoiceDeactivationFailed, ex, ex.Message);
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_DEACTIVATION_REQUESTSAVEFAILURE.AddPar("Fonia"), ex);
            }
            finally
            {
                provisioningLock.Release();
            }
        }

        private void SaveRequest()
        {
            int additionalServiceId = voice.VoiceAdditionalServiceId;

            try
            {
                deactivationDay = fiberVoiceProvisioningHelper.GetScheduledDeactivationDay(service, additionalServiceId);
            }
            catch
            {
                deactivationDay = DateTime.UtcNow;
            }

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(additionalServiceId, DTO.Enums.ServiceStatus.ToBeDeactivated, null, deactivationDay, workOrderId);
                deliveryModelInterface.SetFiberServiceWorkOrderOFServiceId(workOrderId, service.OFServiceId);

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
