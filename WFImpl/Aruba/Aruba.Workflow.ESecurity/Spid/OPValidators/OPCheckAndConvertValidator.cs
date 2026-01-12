using Aruba.Business.DTO.ESecurity;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.Spid.OPValidators
{
    public class OPCheckAndConvertValidator : WorkflowOperationValidatorBase<UpdateSpidDataRequest>
    {
        public override void Validate(UpdateSpidDataRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("OPCheckAndConvertValidator", "UpdateSpidDataRequest"));

        }
    }
}
