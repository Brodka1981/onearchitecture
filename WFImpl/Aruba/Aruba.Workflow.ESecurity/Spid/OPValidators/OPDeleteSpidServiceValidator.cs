using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.Spid.OPValidators
{
    public class OPDeleteSpidServiceValidator : WorkflowOperationValidatorBase<DeleteSpidServiceRequest>
    {
        public OPDeleteSpidServiceValidator() : base() { }

        public override void Validate(DeleteSpidServiceRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("OPDeleteSpidServiceValidator", "DeleteSpidServiceRequest"));

            if (body.ListOfServiceID == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("OPDeleteSpidServiceValidator", "DeleteSpidServiceRequest.ListOfServiceID"));

        }
    }
}
