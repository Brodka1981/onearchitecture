using System.Linq;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Business.DTO.ESecurity;

namespace Aruba.WebApi.ESecurity.Controllers.Spid
{
    public class FilterSpidShipmentPIValidator : ApiControllerValidatorBase<SpidShipmentFilterPIRequest>
    {
        public FilterSpidShipmentPIValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(SpidShipmentFilterPIRequest body)
        {
            // Check Entire input request
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_REQUEST_NULL);
        }
    }
}