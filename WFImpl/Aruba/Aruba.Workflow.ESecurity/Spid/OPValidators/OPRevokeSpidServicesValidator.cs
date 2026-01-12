using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.Spid.OPValidators
{
    public class OPRevokeSpidServicesValidator : WorkflowOperationValidatorBase<RevokeSpidServicesRequest>
    {
        public override void Validate(RevokeSpidServicesRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("OPRevokeSpidServicesValidator", "RevokeSpidServicesRequest"));       }
    }
}
