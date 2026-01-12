using System.Configuration;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.Spid.OPValidators
{
    public class OPCreateRequestForUpdateSpidDataValidator : WorkflowOperationValidatorBase<MergeSpidDataRequest>
    {
        public OPCreateRequestForUpdateSpidDataValidator() : base() { }

        public override void Validate(MergeSpidDataRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPCreateRequestForUpdateSpidDataValidator", "MergeSpidDataRequest"));

            if (body.IDAnagraficaTechnorail <= 0)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPCreateRequestForUpdateSpidDataValidator", "IDAnagraficaTechnorail.ServiceID"));

            int g;
            if (ConfigurationManager.AppSettings["Spid.IDArticleOrder"] == null
                || string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.IDArticleOrder"].ToString())
                || !int.TryParse(ConfigurationManager.AppSettings["Spid.IDArticleOrder"], out g)
                )
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("OPCreateRequestForUpdateSpidDataValidator", "Config : Spid.IDArticleOrder"));

        }
    }
}
