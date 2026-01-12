using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.AutoRenew
{
    public class SetConnectivityAutoRenewValidator : ApiControllerValidatorBase<DTO.SetConnectivityAutoRenewParameter>
    {
        public SetConnectivityAutoRenewValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.SetConnectivityAutoRenewParameter request)
        {
            if (request.ConnectivityType != DTO.Enums.ConnectivityType.Fiber) return;

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);

            Business.ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (service == null || Controller.IsCustomer && Controller.UserContext.UserName != service.Login)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBER_AUTORENEW_SERVICE_NOTFOUND.AddPar(request.ServiceId));
            }
        }
    }
}