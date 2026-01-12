using System.Linq;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public sealed class WFBlackListFpsValidator : WorkflowOperationValidatorBase<DTO.BlacklistFps>
    {
        static readonly string[] AllowedBlacklistKinds = new[]
        {
            "BLACKLIST_CLOUD_INT",
            "BLACKLIST_LOGIN_CLOUD",
            "BLACKLIST_LOGIN_CLOUD_ABUSE"
        };

        public override void Validate(DTO.BlacklistFps body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_REQUEST);

            if (!AllowedBlacklistKinds.Contains(body.BlacklistKind))
                throw new WorkflowOperationException(MessageCodesBlacklist.ERR_BLACKLIST_INVALID_KIND);
        }
    }
}
