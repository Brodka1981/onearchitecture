using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using Aruba.Business.ReadModel.Enums;
using DTO = Aruba.Business.DTO;
using FiberServiceVoiceActivationType = Aruba.Business.DTO.Enums.FiberServiceVoiceActivationType;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPFiberServiceVoiceForceNewLineActivation : OperationBase<DTO.FiberServiceVoiceForceNewLineActivationRequest, ReadModel.FiberServiceVoiceForceNewLineActivationResponse, NullWorkflowOperationValidator<DTO.FiberServiceVoiceForceNewLineActivationRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly FiberVoiceProvisioningHelper fiberVoiceProvisioningHelper;

        public OPFiberServiceVoiceForceNewLineActivation(DTO.FiberServiceVoiceForceNewLineActivationRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            fiberVoiceProvisioningHelper = new FiberVoiceProvisioningHelper(deliveryModelInterface, deliveryReadModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceVoiceForceNewLineActivationResponse();

            deliveryModelInterface.BeginTransaction();

            try
            {
                var fiberServiceVoice = deliveryReadModelInterface.GetFiberServiceVoice(Parameter.ServiceId);
         
                fiberVoiceProvisioningHelper.ResetVoiceDocuments(Parameter.ServiceId, Parameter.OperatorName, fiberServiceVoice);

                deliveryModelInterface.SetFiberServiceVoiceActivationType(Parameter.ServiceId,
                    FiberServiceVoiceActivationType.NewActivation);
                
                if (fiberServiceVoice.RequestedFrom == TypologyRequestedFrom.Carrello)
                {
                    deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(Parameter.ServiceId,
                        DTO.Enums.FiberServiceVoiceProvisioningStatus.Waiting,
                        DTO.Enums.ServiceStatus.ProvisioningReady);
                }
                else
                {
                    deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(Parameter.ServiceId,
                        DTO.Enums.FiberServiceVoiceProvisioningStatus.Waiting,
                        DTO.Enums.ServiceStatus.UserCreation);
                }

                // fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, fiberServiceVoiceAdditionalService.PendingWorkOrderId.Value,
                //     $"Attivazione manuale forzata da {Parameter.OperatorName}", true,
                //     DTO.Enums.FiberServiceEventType.VoiceActivationForced);
                
                deliveryModelInterface.InsertServiceNote(Parameter.ServiceId, "Tipo attivazione della linea voce forzato in 'Nuova linea'", Parameter.OperatorName);

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_FORCE_NEW_LINE_ACTIVATION, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
