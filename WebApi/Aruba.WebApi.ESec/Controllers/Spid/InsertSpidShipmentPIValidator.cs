using System.Linq;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Business.DTO.ESecurity;

namespace Aruba.WebApi.ESecurity.Controllers.Spid
{
    public class InsertSpidShipmentPIValidator : ApiControllerValidatorBase<SpidShipmentPIRequest>
    {
        public InsertSpidShipmentPIValidator(ApiControllerBase controller) : base(controller) {}

        public override void Validate(SpidShipmentPIRequest body)
        {
            // Check Entire input request
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_REQUEST_NULL);

            // Check input
            if (body.OrderToWork == null || !body.OrderToWork.Any())
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICES_EMPTY);

            // Check XSS Attach or Id not valid
            if (body.IDTechnorailState < 0)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_INVALID_PARAMETERS);

            body.OrderToWork.ForEach( ele =>
                {
                    if (ele.IDOrdine < 0)
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_ORDER_NOT_FOUND);
                    if (string.IsNullOrEmpty(ele.IDMultiOrdine))
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_ORDER_NOT_FOUND);
                }
            );
        }
    }
}