using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.Mail;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Text.RegularExpressions;
using Aruba.Business.ReadModel.AUTH;

namespace Aruba.Workflow.WebApi.Controllers.Contact
{
    public class PostSupportRequestValidator : ApiControllerValidatorBase<PostSupportRequest>
    {
        public PostSupportRequestValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(PostSupportRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesAskme.VLD_SUPPORTREQUEST_INVALID_PARAMETERS);

            if (string.IsNullOrEmpty(body.Description))
                throw new WorkflowOperationException(MessageCodesAskme.VLD_SUPPORTREQUEST_DESCRIPTION_REQUIRED);

            if (string.IsNullOrEmpty(body.ParentCode))
                throw new WorkflowOperationException(MessageCodesAskme.VLD_SUPPORTREQUEST_PARENTCODE_REQUIRED);

            if (string.IsNullOrEmpty(body.PriorityCode))
                throw new WorkflowOperationException(MessageCodesAskme.VLD_SUPPORTREQUEST_PRIORITYCODE_REQUIRED);

            if (string.IsNullOrEmpty(body.RequestTypeCode))
                throw new WorkflowOperationException(MessageCodesAskme.VLD_SUPPORTREQUEST_REQUESTTYPECODE_REQUIRED);

            if (string.IsNullOrEmpty(body.ServiceCode))
                throw new WorkflowOperationException(MessageCodesAskme.VLD_SUPPORTREQUEST_SERVICECODE_REQUIRED);

            if (string.IsNullOrEmpty(body.Subject))
                throw new WorkflowOperationException(MessageCodesAskme.VLD_SUPPORTREQUEST_SUBJECT_REQUIRED);

            if (Controller.UserContext.Provider == AuthProviders.AuthProvider_Cloud && ( body.ServiceCode != "CLOUD" || body.ParentCode != "CLOUD"))
                throw new WorkflowOperationException(MessageCodesAskme.VLD_SUPPORTREQUEST_INVALID_USER_TYPE);
        }
    }
}