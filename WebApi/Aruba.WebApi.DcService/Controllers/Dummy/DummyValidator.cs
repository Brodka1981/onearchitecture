using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.DcService.Controllers.Dummy
{
    public class PostDummyValidator : ApiControllerValidatorBase<DTO.Dummy>
    {
        public PostDummyValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.Dummy body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesDummy.VLD_DUMMY_REQUIRED);
            if (string.IsNullOrEmpty(body.Name))
                throw new WorkflowOperationException(MessageCodesDummy.VLD_DUMMY_NAME_REQUIRED);
            if (!string.IsNullOrEmpty(body.Name) && body.Name == ".")
                throw new WorkflowOperationException(MessageCodesDummy.VLD_DUMMY_NAME_INVALID.AddPar(body.Name));
        }
    }

    public class PutDummyValidator : ApiControllerValidatorBase<DTO.Dummy>
    {
        public PutDummyValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.Dummy body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesDummy.VLD_DUMMY_REQUIRED);
            if (string.IsNullOrEmpty(body.Name))
                throw new WorkflowOperationException(MessageCodesDummy.VLD_DUMMY_NAME_REQUIRED);
            if (body.DummyID <= 0)
                throw new WorkflowOperationException(MessageCodesDummy.VLD_DUMMY_ID_REQUIRED);
        }
    }

    public class DeleteDummyValidator : ApiControllerValidatorBase<DTO.Dummy>
    {
        public DeleteDummyValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.Dummy body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesDummy.VLD_DUMMY_REQUIRED);
            if (body.DummyID <= 0)
                throw new WorkflowOperationException(MessageCodesDummy.VLD_DUMMY_ID_REQUIRED);
        }
    }
}
