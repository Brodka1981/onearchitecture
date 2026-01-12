using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.Auth
{
    public class DeleteAuthValidator : ApiControllerValidatorBase<DTO.UserAuthData>
    {
        public DeleteAuthValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.UserAuthData body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodeAuth.VLD_AUTH_USER_AUTH_DATA_REQUIRED);
        }
    }

    public class PutAuthValidator : ApiControllerValidatorBase<DTO.UserAuthData>
    {
        public PutAuthValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.UserAuthData body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodeAuth.VLD_AUTH_USER_AUTH_DATA_REQUIRED);
            if (string.IsNullOrEmpty(body.Login) || string.IsNullOrEmpty(body.Password))
                throw new WorkflowOperationException(MessageCodeAuth.VLD_AUTH_USER_CREDENTIALS_REQUIRED);
        }
    }

    public class PostAuthValidator : ApiControllerValidatorBase<DTO.UserAuthData>
    {
        public PostAuthValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.UserAuthData body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodeAuth.VLD_AUTH_USER_AUTH_DATA_REQUIRED);
            if (string.IsNullOrEmpty(body.Login) || string.IsNullOrEmpty(body.Password))
                throw new WorkflowOperationException(MessageCodeAuth.VLD_AUTH_USER_CREDENTIALS_REQUIRED);
        }
    }
}