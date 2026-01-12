using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberServiceMonitoring.Validators
{
    public class GetRadiusEventsValidator : ApiControllerValidatorBase<DTO.GetRadiusEventsParameters>
    {
        public GetRadiusEventsValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.GetRadiusEventsParameters request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }

            if (request.PageSize < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICEMONITORING_PAGESIZENOTVALID);
            }

            if (request.CurrentPage < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICEMONITORING_CURRENTPAGENOTVALID);
            }

            if (!string.IsNullOrWhiteSpace(request.Kit))
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
                ReadModel.FiberServiceKit kit = deliveryReadModelInterface.GetFiberServiceKits(request.Kit).SingleOrDefault();

                if (kit == null) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_NETWORKPROVISIONINGPARAMETERS_GETKITS_KITNOTVALID.AddPar(request.Kit));
            }
        }
    }
}