using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO.CONNECTIVITY.Acs;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class FiberServicePushVoipSettingsValidator : ApiControllerValidatorBase<DTO.FiberServicePushVoipSettingsRequest>
    {
        public FiberServicePushVoipSettingsValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberServicePushVoipSettingsRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDSERVICEID);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);

            var fiberService = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDSERVICEID);

            }

            if (string.IsNullOrWhiteSpace(request.Domain))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDREQUEST);
            }

            if (string.IsNullOrWhiteSpace(request.Uri))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDREQUEST);
            }

            if (string.IsNullOrWhiteSpace(request.Username))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDREQUEST);
            }

            if (string.IsNullOrWhiteSpace(request.DN))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDREQUEST);
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDREQUEST);
            }

            if (string.IsNullOrWhiteSpace(request.Group))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDREQUEST);
            }
        }
    }
}