using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common;
using System;
using System.Linq;
using Aruba.Business.DTO.CONNECTIVITY.MessageNet;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPFiberServiceVoiceCreateMNUser : OperationBase<DTO.FiberServiceVoiceCreateMNUserRequest, ReadModel.FiberServiceVoiceCreateMNUserResponse, NullWorkflowOperationValidator<DTO.FiberServiceVoiceCreateMNUserRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private readonly FiberVoiceProvisioningHelper fiberVoiceProvisioningHelper;
        private IntegrationHelper integrationHelper;

        public OPFiberServiceVoiceCreateMNUser(DTO.FiberServiceVoiceCreateMNUserRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            fiberVoiceProvisioningHelper = new FiberVoiceProvisioningHelper(deliveryModelInterface, deliveryReadModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceVoiceCreateMNUserResponse();

            try
            {
                var fiberService = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
                var fiberServiceVoice = deliveryReadModelInterface.GetFiberServiceVoice(Parameter.ServiceId);
                var anagrafica = technoCustReadModelInterface.GetAnagraficaByLoginId(fiberService.LoginID);
                var anagraficaDetails = technoCustReadModelInterface.GetAnagraficaDetails(anagrafica.IDAnagrafica);

                int workOrderId = fiberVoiceProvisioningHelper.GetOrCreateVoiceWorkOrder(new DTO.FiberServiceWorkOrder
                {
                    Type = DTO.Enums.FiberServiceWorkOrderType.VoiceActivation,
                    FiberServiceId = Parameter.ServiceId,
                    OrderId = null,
                    OrderCodeOLO = $"Voice_{fiberServiceVoice.VoiceAdditionalServiceId}A",
                    StartDateUtc = DateTime.Now,
                    Status = DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationStarted
                });

                integrationHelper = new IntegrationHelper(deliveryModelInterface, deliveryReadModelInterface, workOrderId, ParentWorkflow);

                string userId = fiberServiceVoice.MessageNetUserId;
                if (string.IsNullOrEmpty(userId))
                {
                    var createUserResult = integrationHelper.MNCreateUser(anagraficaDetails, out userId);
                    if (!createUserResult)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_CREATEUSER);
                    }
                }

                deliveryModelInterface.SetFiberServiceVoiceMessageNetUserId(fiberService.ServiceID, userId, null);

                var attachments = Parameter.DocumentAttachments
                    .Select(x => new FormAttachment(x.FileName, x.Content.GetClearValue())).ToList();

                string documentId;
                var uploadDocumentResult = integrationHelper.MNUploadDocumentIdentity(userId,
                    ReadModel.Enums.CustomerDocumentType.IdentityCard,
                    Parameter.DocumentIssueDate, Parameter.DocumentExpiringDate,
                    Parameter.DocumentNumber.GetClearTextValue(), attachments, out documentId);
                if (!uploadDocumentResult)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_UPLOADIDDOCUMENT);
                }

                deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(fiberService.ServiceID,
                    DTO.Enums.FiberServiceVoiceProvisioningStatus.Activating,
                    DTO.Enums.ServiceStatus.Activating);
            }
            catch (WorkflowOperationException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_CREATEUSER, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
