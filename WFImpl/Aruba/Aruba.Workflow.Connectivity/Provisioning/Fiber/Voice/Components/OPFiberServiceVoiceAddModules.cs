using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPFiberServiceVoiceAddModules : OperationBase<DTO.FiberServiceVoiceAddModulesRequest, ReadModel.FiberServiceVoiceAddModulesResponse, NullWorkflowOperationValidator<DTO.FiberServiceVoiceAddModulesRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly FiberVoiceProvisioningHelper fiberVoiceProvisioningHelper;
        
        private int workOrderId;
        private IntegrationHelper integrationHelper;

        public OPFiberServiceVoiceAddModules(DTO.FiberServiceVoiceAddModulesRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            fiberVoiceProvisioningHelper = new FiberVoiceProvisioningHelper(deliveryModelInterface, deliveryReadModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceVoiceAddModulesResponse();

            if (Parameter.DocumentId.HasValue)
            {
                deliveryModelInterface.SetFiberServiceVoiceCustomerDocumentId(Parameter.ServiceId, Parameter.DocumentId.Value);
            }

            var fiberService = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
            var fiberServiceVoice = deliveryReadModelInterface.GetFiberServiceVoice(fiberService.ServiceID);
            var voiceModules = deliveryReadModelInterface.GetFiberServiceVoiceModules(fiberService.ServiceID);

            var customerDocument = deliveryReadModelInterface.GetCustomerDocumentById(fiberServiceVoice.ServiceCustomerDocumentId.Value);
            var voiceFiles = customerDocument.Files.Where(x => x.FileType == ReadModel.Enums.CustomerDocumentFileType.Voice);

            var doUploadImmediately = !string.IsNullOrEmpty(fiberServiceVoice.MessageNetUserId)
                && fiberServiceVoice.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.DocumentsNotValid;

            if (doUploadImmediately)
            {
                workOrderId = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(Parameter.ServiceId, DTO.Enums.FiberServiceWorkOrderType.VoiceActivation).WorkOrderId;
                integrationHelper = new IntegrationHelper(deliveryModelInterface, deliveryReadModelInterface, workOrderId, ParentWorkflow);
            }

            foreach (var voiceFile in voiceFiles)
            {
                var fileModule = voiceModules.FirstOrDefault(x => x.FileId == voiceFile.CustomerDocumentFileId);
                int moduleId;

                if (fileModule == null)
                {
                    moduleId = deliveryModelInterface.AddFiberServiceVoiceModule(fiberService.ServiceID, voiceFile.CustomerDocumentFileId);
                }
                else
                {
                    moduleId = fileModule.ModuleId;
                }

                if (doUploadImmediately && string.IsNullOrEmpty(fileModule?.MessageNetDocumentId)) // And not already uploaded
                {
                    string messageNetDocumentId;
                    var uploadSuccess = integrationHelper.MNUploadDocumentPortability(fiberServiceVoice.MessageNetUserId,
                        fiberServiceVoice.NumberPortabilityId,
                        fiberServiceVoice.ServiceCustomerDocumentId.Value, voiceFile.CustomerDocumentFileId,
                        Parameter.OperatorName ?? UserContext.UserName, out messageNetDocumentId);
                    if (!uploadSuccess)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEVOICE_MESSAGENETERROR);
                    }

                    deliveryModelInterface.SetFiberServiceVoiceModuleMessageNetDocumentId(moduleId, messageNetDocumentId);
                }
            }

            if (doUploadImmediately)
            {
                deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(fiberService.ServiceID,
                    DTO.Enums.FiberServiceVoiceProvisioningStatus.DocumentsValidating);

                deliveryModelInterface.SetFiberServiceVoiceModuleReplaced(fiberService.ServiceID);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
