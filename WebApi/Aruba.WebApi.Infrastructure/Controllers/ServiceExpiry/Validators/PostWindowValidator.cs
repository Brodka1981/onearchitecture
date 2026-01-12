using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using MC = Aruba.Interfaces.Infrastructure.Model.MessageCodes;

namespace Aruba.WebApi.Infrastructure.Controllers.ServiceExpiry.Validators
{
    public class PostWindowValidator : ApiControllerValidatorBase<DTO.PostWindow>
    {
        public PostWindowValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PostWindow body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodesServiceExpiry.VLD_SERVICEEXPIRY_INVALID_REQUEST);

        }
    }
}