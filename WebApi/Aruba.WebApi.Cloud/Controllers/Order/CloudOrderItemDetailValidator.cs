using Aruba.Business.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Cloud.Controllers.Order
{
    public class CloudOrderItemDetailValidator : ApiControllerValidatorBase<CloudOrderItemDetail>
    {
        public CloudOrderItemDetailValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(CloudOrderItemDetail body)
        {

        }
    }
}