using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Configuration;

namespace Aruba.Workflow.ESecurity.Spid.WFValidators
{
    public class WFSpidAutoRenewValidator : WorkflowOperationValidatorBase<SpidOrderToRenew>
    {
        public override void Validate(SpidOrderToRenew body)
        {
            int test;
            string exentricaApiDomain = ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"];
            if (string.IsNullOrWhiteSpace(exentricaApiDomain))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewValidator", "Config : Spid.ExentricaApiDomain"));

            string exentricaApiUserName = ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"];
            if (string.IsNullOrWhiteSpace(exentricaApiUserName))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewValidator", "Config : Spid.ExentricaApiUserName"));

            string exentricaApiPassword = ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"];
            if (string.IsNullOrWhiteSpace(exentricaApiPassword))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewValidator", "Config : Spid.ExentricaApiPassword"));

            if (!int.TryParse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"], out test))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewValidator", "Config : Spid.Renew.DaysBeforeExpire"));

            string conventionCodeImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"];
            if (string.IsNullOrWhiteSpace(conventionCodeImportBE))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewValidator", "Config : Spid.Import.ConventionCodeImportBE"));

            string conventionCodeRenewImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"];
            if (string.IsNullOrWhiteSpace(conventionCodeRenewImportBE))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewValidator", "Config : Spid.Import.ConventionCodeRenewImportBE"));

            string productOTPMobile = ConfigurationManager.AppSettings["Spid.ProductOTPMobile"];
            if (string.IsNullOrWhiteSpace(productOTPMobile))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewValidator", "Config : Spid.ProductOTPMobile"));

            string idArticleOrder = ConfigurationManager.AppSettings["Spid.IDArticleOrder"];
            if (string.IsNullOrWhiteSpace(idArticleOrder)
                && !int.TryParse(idArticleOrder, out test))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewValidator", "Config : Spid.IDArticleOrder"));
        }
    }
}
