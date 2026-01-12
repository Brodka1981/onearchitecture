using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Delivery.Controllers.ServiceNote.Validators
{
    public class PostNoteValidator : ApiControllerValidatorBase<DTO.DeliveryServiceNote>
    {
        public PostNoteValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.DeliveryServiceNote request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesDelivery.VLD_DELIVERY_SERVICENOTE_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesDelivery.VLD_DELIVERY_SERVICENOTE_COMMON_SERVICENOTSPECIFIED);
            }

            if (string.IsNullOrWhiteSpace(request.Content))
            {
                throw new WorkflowOperationException(MessageCodesDelivery.VLD_DELIVERY_SERVICENOTE_NOTES_CONTENTNOTSPECIFIED);
            }
        }
    }
}