using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class DeleteStopGoValidator : ApiControllerValidatorBase<DTO.FiberServiceDeleteStopGoRequest>
    {
        public DeleteStopGoValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberServiceDeleteStopGoRequest request)
        {
            if (request.StopGoID < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_STOPGONOTSPECIFIED);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);

            var stopGo = deliveryReadModelInterface.GetFiberServiceStopGo(request.StopGoID);
            if (stopGo == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_STOPGONOTVALID);
            }

            Business.ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(stopGo.ServiceID);
            if (service == null || Controller.IsCustomer && Controller.UserContext.UserName != service.Login)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            if (stopGo.StopDate <= DateTime.UtcNow)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_STOPGOISENDED);
            }

            if (Controller.UserContext.SubjectType == SubjectType.Customer && stopGo.StartDate <= DateTime.Now)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_ISUSERNOTAUTHORIZEDTOCANCELSTOGO);
            }
        }
    }
}
