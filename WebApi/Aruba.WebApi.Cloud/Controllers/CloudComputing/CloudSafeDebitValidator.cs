using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Cloud.Controllers.CloudComputing
{
    public class CloudSafeDebitValidator : ApiControllerValidatorBase<DTO.CloudSafeDebitRequest>
    {
        public CloudSafeDebitValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.CloudSafeDebitRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CLOUDSAFEDEBIT_NULL_REQUEST);

            if (body.Amount < 0)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CLOUDSAFEDEBIT_NEGATIVE_AMOUNT);
            }

            if (body.IsRefund < 0 || body.IsRefund > 1) {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CLOUDSAFEDEBIT_VALUEERROR_ISREFUND);
            }

        }
    }
}