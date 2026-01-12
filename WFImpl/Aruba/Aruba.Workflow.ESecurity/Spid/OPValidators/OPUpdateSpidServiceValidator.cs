using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;

namespace Aruba.Workflow.ESecurity.Spid.OPValidators
{
    public class OPUpdateSpidServiceValidator : WorkflowOperationValidatorBase<IList<UpdateSpidServiceDataRequest>>
    {
        public OPUpdateSpidServiceValidator() : base() { }

        public override void Validate(IList<UpdateSpidServiceDataRequest> body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPUpdateSpidServiceValidator", "List<UpdateSpidServiceDataRequest>"));
        }
    }
}