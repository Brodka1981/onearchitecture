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
    public class PostSupportRequestCommentValidator : ApiControllerValidatorBase<PostSupportRequestComment>
    {
        public PostSupportRequestCommentValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(PostSupportRequestComment body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesAskme.VLD_SUPPORTREQUEST_INVALID_PARAMETERS);

            if (string.IsNullOrEmpty(body.Note))
                throw new WorkflowOperationException(MessageCodesAskme.VLD_SUPPORTREQUEST_NOTE_REQUIRED);

            if (body.RequestId < 1)
                throw new WorkflowOperationException(MessageCodesAskme.VLD_SUPPORTREQUEST_REQUESTID_REQUIRED);            
            
        }
    }
}