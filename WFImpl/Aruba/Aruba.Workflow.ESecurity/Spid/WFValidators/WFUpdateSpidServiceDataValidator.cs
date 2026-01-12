using Aruba.Business.DTO.ESecurity;
using Aruba.MessageBrokerSystem.Entities;
using System.Configuration;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class WFUpdateSpidServiceDataValidator : WorkflowOperationValidatorBase<UpdateSpidDataRequest>
    {
        public override void Validate(UpdateSpidDataRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFUpdateSpidServiceDataValidator", "UpdateSpidDataRequest"));
       
            string conventionCodeImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"] ?? "";
            if (string.IsNullOrWhiteSpace(conventionCodeImportBE))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFUpdateSpidServiceDataValidator", "Config : Spid.Import.ConventionCodeImportBE"));

            string conventionCodeRenewImportBE = ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"] ?? "";
            if (string.IsNullOrWhiteSpace(conventionCodeRenewImportBE))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFUpdateSpidServiceDataValidator", "Config : Spid.Import.ConventionCodeRenewImportBE"));

            string daysBeforeExpire = ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"] ?? "";
            int spidRenewDaysLimit;
            if (!int.TryParse(daysBeforeExpire, out spidRenewDaysLimit))
                if (string.IsNullOrWhiteSpace(conventionCodeRenewImportBE))
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFUpdateSpidServiceDataValidator", "Config : Spid.Renew.DaysBeforeExpire"));

        }
    }
}

