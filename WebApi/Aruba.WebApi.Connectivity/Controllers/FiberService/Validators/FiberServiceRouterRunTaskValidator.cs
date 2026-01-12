using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using ACS = Aruba.Interfaces.Connectivity.Acs;
using DTO = Aruba.Business.DTO.CONNECTIVITY.Acs;
using System.Data;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class FiberServiceRouterRunTaskValidator : ApiControllerValidatorBase<DTO.FiberServiceRouterRunTaskRequest>
    {
        public FiberServiceRouterRunTaskValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberServiceRouterRunTaskRequest request)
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
        }
    }
}