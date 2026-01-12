using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Cloud.Controllers.PleskLicense.Validators
{
    internal class PutPleskTuxCareQueueRequestValidator : ApiControllerValidatorBase<DTO.PutPleskTuxCareQueueRequest>
    {
        public PutPleskTuxCareQueueRequestValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PutPleskTuxCareQueueRequest body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_PLESKTUXCARE_INVALID_REQUEST
                    .AddPar("body cannot be null"));
            }

            if (body.QueueID <= 0)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_PLESKTUXCARE_INVALID_REQUEST
                    .AddPar("invalid QueueID"));
            }
            if (string.IsNullOrWhiteSpace(body.Status))
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_PLESKTUXCARE_INVALID_REQUEST
                    .AddPar("Status cannot be null or empty"));
            }
            else if (!body.Status.Equals("Done", StringComparison.OrdinalIgnoreCase) &&
                !body.Status.Equals("Error", StringComparison.OrdinalIgnoreCase))
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_PLESKTUXCARE_INVALID_REQUEST
                    .AddPar("Invalid Status. Accepted values are Done or Error"));
            }
        }
    }
}