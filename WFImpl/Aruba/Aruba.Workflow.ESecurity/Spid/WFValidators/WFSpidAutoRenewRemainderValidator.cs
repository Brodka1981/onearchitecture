using System.Configuration;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.Spid.WFValidators
{
    public class WFSpidAutoRenewRemainderValidator : WorkflowOperationValidatorBase<SpidOrderToRenew>
    {
        public override void Validate(SpidOrderToRenew body)
        {
            int test;

            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewRemainderValidator", "SpidOrderToRenew"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewRemainderValidator", "Config : Spid.ExentricaApiDomain"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewRemainderValidator", "Config : Spid.ExentricaApiUserName"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewRemainderValidator", "Config : Spid.ExentricaApiPassword"));

            if (!int.TryParse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"], out test))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewRemainderValidator", "Config : Spid.Renew.DaysBeforeExpire"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewRemainderValidator", "Config : Spid.Import.ConventionCodeImportBE"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewRemainderValidator", "Config : Spid.ConventionCodeRenewImportBE"));
        }
    }
}
