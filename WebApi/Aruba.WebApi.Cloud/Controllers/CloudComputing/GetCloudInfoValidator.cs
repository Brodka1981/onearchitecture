using System;
using System.Web;
using Aruba.Business.DTO.ReverseDNS;
using Aruba.Business.ReadModel.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Cloud.Controllers.CloudComputing
{
    public class GetCloudInfoValidator : ApiControllerValidatorBase<DTO.GetCloudInfoRequest>
    {
        public GetCloudInfoValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.GetCloudInfoRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_GETCLOUDINFO_NULL_REQUEST);
            if (string.IsNullOrEmpty(body.Username) && string.IsNullOrEmpty(body.VirtualMachineUniqueName) && body.UserID <= 0)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_GETCLOUDINFO_PARS_EMPTY);
        }
    }
}