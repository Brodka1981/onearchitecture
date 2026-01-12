using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class FiberServiceVoiceRechargeValidator : ApiControllerValidatorBase<DTO.FiberServiceVoiceRechargeRequest>
    {
        private readonly decimal[] RechargeValues = ConfigurationManager.AppSettings["Fiber.Voice.RechargeValues"].Split(';').Select(x => decimal.Parse(x)).ToArray();

        public FiberServiceVoiceRechargeValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberServiceVoiceRechargeRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            if (request.PaymentDeviceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_VOICE_RECHARGE_DEVICEIDNOTSPECIFIED);
            }

            //if (request.PaymentDeviceType < 1)
            //{
            //    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_VOICE_RECHARGE_DEVICETYPENOTSPECIFIED);
            //}

            if (!RechargeValues.Contains(request.Amount))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_VOICE_RECHARGE_AMOUNTNOTVALID);
            }

            if (string.IsNullOrWhiteSpace(request.RequestId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_VOICE_RECHARGE_REQUESTIDNOTSPECIFIED);
            }

            var fiberService = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            if (Controller.IsCustomer && Controller.UserContext.UserName != fiberService.Login)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_SERVICE_NOT_FOUND);
            }

            if (!fiberService.VoiceAdditionalServiceId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_EXIST);
            }

            if (fiberService.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.Active
                && fiberService.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.ToBeDeactivated)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_NOTACTIVE);
            }
        }
    }
}
