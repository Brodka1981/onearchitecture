using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using MC = Aruba.Interfaces.Infrastructure.Model.MessageCodes;

namespace Aruba.WebApi.Infrastructure.Controllers.ServiceExpiry.Validators
{
    public class DeleteChannelInternalValidator : ApiControllerValidatorBase<DTO.DeleteChannelInternal>
    {
        public DeleteChannelInternalValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.DeleteChannelInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodesServiceExpiry.VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_BODY_NULL);

            if (string.IsNullOrEmpty(body.ProductCode))
                throw new WorkflowOperationException(MC.MessageCodesServiceExpiry.VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_PRODUCTCODE_NULL);
            if (string.IsNullOrEmpty(body.ChannelType))
                throw new WorkflowOperationException(MC.MessageCodesServiceExpiry.VLD_SERVICEEXPIRY_INVALID_DELETE_REQUEST_CHANNELTYPE_NULL);

        }
    }
}