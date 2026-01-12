using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.ESecurity.Controllers.Spid
{
    public class PostDeliveredSpidOtpServicesValidator : ApiControllerValidatorBase<DTO.PostDeliveredSpidOtpServicesRequest>
    {
        public PostDeliveredSpidOtpServicesValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.PostDeliveredSpidOtpServicesRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_REQUEST_NULL);

            if (body.Services == null || !body.Services.Any())
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICES_EMPTY);
        }
    }
}