using System.Linq;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Business.DTO.ESecurity;

namespace Aruba.WebApi.ESecurity.Controllers.Spid
{
    public class UpdateSpidShipmentPIValidator : ApiControllerValidatorBase<UpdateSpidShipmentOrderPIRequest>
    {
        public UpdateSpidShipmentPIValidator(ApiControllerBase controller) : base(controller) {}

        public override void Validate(UpdateSpidShipmentOrderPIRequest body)
        {
            // Check Entire input request
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_REQUEST_NULL);

            // Check input
            if (body.OrderToUpdate == null || !body.OrderToUpdate.Any())
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICES_EMPTY);
            
            body.OrderToUpdate.ForEach( ele =>
                {
                 if(  ele.IDShip < 0
                   || ele.IDShipOrder < 0
                   || ele.IDOrder < 0
                   || ele.IDTechnorailState < 0
                   || string.IsNullOrEmpty(ele.IDMultiOrder)                    
                   )
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_INVALID_PARAMETERS);
                }
            );
        }
    }
}

