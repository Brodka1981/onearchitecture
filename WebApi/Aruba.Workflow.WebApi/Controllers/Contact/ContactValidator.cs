using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.Mail;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Text.RegularExpressions;

namespace Aruba.Workflow.WebApi.Controllers.Contact
{
    public class ContactValidator : ApiControllerValidatorBase<PostContactParameters>
    {
        public ContactValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(PostContactParameters body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesNotification.VLD_CONTACT_INVALID_PARAMETERS);

            if (body.RequestTypeId < 1)
                throw new WorkflowOperationException(MessageCodesNotification.VLD_CONTACT_INVALID_REQUEST_TYPE);
        }
    }
}