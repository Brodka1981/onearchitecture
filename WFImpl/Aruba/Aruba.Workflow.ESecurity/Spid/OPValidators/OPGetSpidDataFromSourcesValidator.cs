using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.Spid.OPValidators
{
    public class OPGetSpidDataFromSourcesValidator : WorkflowOperationValidatorBase<int>
    {
        public OPGetSpidDataFromSourcesValidator() : base() { }

        public override void Validate(int idAnagraficaTechnorail)
        {

            if (idAnagraficaTechnorail <= 0)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPGetSpidDataFromSourcesValidator", "IDAnagraficaTechnorail"));

        }
    }
}
