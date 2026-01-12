using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using MC = Aruba.Interfaces.Infrastructure.Model.MessageCodes;

namespace Aruba.WebApi.Infrastructure.Controllers.ServiceExpiry.Validators
{
    public class DeleteChannelRecipientInternalValidator : ApiControllerValidatorBase<DTO.DeleteChannelRecipientInternal>
    {
        public DeleteChannelRecipientInternalValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.DeleteChannelRecipientInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodesServiceExpiry.VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_BODY_NULL);

            if (string.IsNullOrEmpty(body.ProductCode))
                throw new WorkflowOperationException(MC.MessageCodesServiceExpiry.VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_PRODUCTCODE_NULL);
            if (string.IsNullOrEmpty(body.ChannelType))
                throw new WorkflowOperationException(MC.MessageCodesServiceExpiry.VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_CHANNELTYPE_NULL);
            if (string.IsNullOrEmpty(body.RecipientCode))
                throw new WorkflowOperationException(MC.MessageCodesServiceExpiry.VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_RECIPIENTCODE_NULL);
        }
    }
}