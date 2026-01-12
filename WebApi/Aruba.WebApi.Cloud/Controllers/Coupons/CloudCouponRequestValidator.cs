using System.Linq;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Cloud.Controllers.Coupons
{
    public class CloudCouponRequestValidator : ApiControllerValidatorBase<PostCloudCouponRequest>
    {
        public CloudCouponRequestValidator(ApiControllerBase controller)
            : base( controller)
        {
            
        }

        public override void Validate(PostCloudCouponRequest cloudCouponRequest)
        {
            if(cloudCouponRequest.CouponRequestItems.Any(x => !string.IsNullOrEmpty(x.RootCompanyPrefixCode) && x.Amount <= 0))
            {
                //throw new WorkflowOperationException();
            }
        }
    }
}