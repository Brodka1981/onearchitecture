using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class GetFiberServiceRouterInfoValidator : ApiControllerValidatorBase<int>
    {
        public GetFiberServiceRouterInfoValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(int serviceId)
        {
            if (serviceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDSERVICEID);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);

            var fiberService = deliveryReadModelInterface.GetFiberService(serviceId);
            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_INVALIDSERVICEID);
            }

            //line have to be active
            if (fiberService.ConnectivityStatus != Business.ReadModel.Enums.ConnectivityServiceStatus.Active &&
                fiberService.ConnectivityStatus != Business.ReadModel.Enums.ConnectivityServiceStatus.Suspended)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_LINENOTACTIVE);
            }

            //check if customer has an aruba modem by contract
            if (string.IsNullOrWhiteSpace(fiberService.OFServiceId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_ACS_NOROUTERID);
            }
        }
    }
}