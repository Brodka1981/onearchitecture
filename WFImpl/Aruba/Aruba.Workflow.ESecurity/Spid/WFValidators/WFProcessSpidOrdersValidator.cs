using System.Configuration;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.Spid.WFValidators
{
    public class WFProcessSpidOrdersValidator : WorkflowOperationValidatorBase<ProcessSpidOrders>
    {
        public override void Validate(ProcessSpidOrders body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFProcessSpidOrdersValidator", "DeleteSpidServiceRequest"));

            int spidRenewDaysLimit;
            if (!int.TryParse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"], out spidRenewDaysLimit))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFProcessSpidOrdersValidator", "Config : spidRenewDaysLimit"));

            var exentricaApiDomain = ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"] ?? "";
            if (string.IsNullOrWhiteSpace(exentricaApiDomain))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFProcessSpidOrdersValidator", "Config : Spid.ExentricaApiDomain"));

            var exentricaApiUserName = ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"] ?? "";
            if (string.IsNullOrWhiteSpace(exentricaApiUserName))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFProcessSpidOrdersValidator", "Config : Spid.ExentricaApiUserName"));

            var exentricaApiPassword = ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"] ?? "";
            if (string.IsNullOrWhiteSpace(exentricaApiPassword))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFProcessSpidOrdersValidator", "Config : Spid.ExentricaApiPassword"));

            string conventionCodeImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"];
            if (string.IsNullOrWhiteSpace(conventionCodeImportBE))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewValidator", "Config : Spid.Import.ConventionCodeImportBE"));

            string conventionCodeRenewImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"];
            if (string.IsNullOrWhiteSpace(conventionCodeRenewImportBE))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidAutoRenewValidator", "Config : Spid.Import.ConventionCodeRenewImportBE"));
        }
    }
}

