using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Configuration;

namespace Aruba.Workflow.ESecurity.Spid.WFValidators
{
    public class WFDeleteSpidServiceValidator : WorkflowOperationValidatorBase<DeleteSpidServiceRequest>
    {
        public override void Validate(DeleteSpidServiceRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFDeleteSpidServiceValidator", "DeleteSpidServiceRequest"));

            if (body.ListOfServiceID == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFDeleteSpidServiceValidator", "DeleteSpidServiceRequest.ListOfServiceID"));

            string exentricaApiDomain = ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"];
            if (string.IsNullOrWhiteSpace(exentricaApiDomain))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFDeleteSpidServiceValidator", "Config : Spid.ExentricaApiDomain"));

            string exentricaApiUserName = ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"];
            if (string.IsNullOrWhiteSpace(exentricaApiUserName))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFDeleteSpidServiceValidator", "Config : Spid.ExentricaApiUserName"));

            string exentricaApiPassword = ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"];
            if (string.IsNullOrWhiteSpace(exentricaApiPassword))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFDeleteSpidServiceValidator", "Config : Spid.ExentricaApiPassword"));

            string conventionCodeImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"] ?? "";
            if (string.IsNullOrWhiteSpace(conventionCodeImportBE))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFDeleteSpidServiceValidator", "Config : Spid.Import.ConventionCodeImportBE"));

            string conventionCodeRenewImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"] ?? "";
            if (string.IsNullOrWhiteSpace(conventionCodeRenewImportBE))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFDeleteSpidServiceValidator", "Config : Spid.Import.ConventionCodeRenewImportBE"));

            string daysBeforeExpire = ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"] ?? "";
            int spidRenewDaysLimit;
            if (!int.TryParse(daysBeforeExpire, out spidRenewDaysLimit))
                if (string.IsNullOrWhiteSpace(conventionCodeRenewImportBE))
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFDeleteSpidServiceValidator", "Config : Spid.Renew.DaysBeforeExpire"));

        }
    }
}
