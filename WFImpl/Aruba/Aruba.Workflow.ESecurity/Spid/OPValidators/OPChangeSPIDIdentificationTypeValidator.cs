using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.Spid.OPValidators
{
    public class OPChangeSPIDIdentificationTypeValidator : WorkflowOperationValidatorBase<ChangeSPIDIdentificationTypeRequest>
    {
        public OPChangeSPIDIdentificationTypeValidator() : base() { }

        public override void Validate(ChangeSPIDIdentificationTypeRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("OPChangeSPIDIdentificationTypeValidator", "DeleteSpidServiceRequest"));

            if (body.ListOfServiceID == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("OPChangeSPIDIdentificationTypeValidator", "ListOfServiceID"));

            switch (body.NewIdentificationTypeId)
            {
                default:
                case (int)AidpRecognitionType.None:
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("OPChangeSPIDIdentificationTypeValidator", "NewIdentificationTypeId"));
            }
        }
    }
}
