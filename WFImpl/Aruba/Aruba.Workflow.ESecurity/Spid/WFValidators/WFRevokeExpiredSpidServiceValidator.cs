using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;

namespace Aruba.Workflow.ESecurity.Spid.WFValidatorsSpid
{
    public class WFRevokeExpiredSpidServiceValidator : WorkflowOperationValidatorBase<RevokeSpidServices>
    {
        public override void Validate(RevokeSpidServices body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFRevokeExpiredSpidServiceValidator", "Aruba.Business.DTO.CancelSpidServices"));

            if (!body.OrderPaymentDeadlineDays.HasValue)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFRevokeExpiredSpidServiceValidator", "body : OrderPaymentDeadlineDays"));

            if (!body.StartingDateTime.HasValue || body.StartingDateTime.Value > DateTime.Now)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFRevokeExpiredSpidServiceValidator", "body : StartingDateTime"));

            if (!body.MaxServicesToRevoke.HasValue || body.MaxServicesToRevoke.Value <= 0)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFRevokeExpiredSpidServiceValidator", "body : MaxServicesToRevoke"));

            if (!body.DayFromNoteToSkip.HasValue || body.DayFromNoteToSkip.Value <= 0)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFRevokeExpiredSpidServiceValidator", "body : DayFromNoteToSkip"));

            var exentricaApiDomain = ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"] ?? "";
            if (string.IsNullOrWhiteSpace(exentricaApiDomain))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFRevokeExpiredSpidServiceValidator", "Config : Spid.ExentricaApiDomain"));

            var exentricaApiUserName = ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"] ?? "";
            if (string.IsNullOrWhiteSpace(exentricaApiUserName))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFRevokeExpiredSpidServiceValidator", "Config : Spid.ExentricaApiUserName"));

            var exentricaApiPassword = ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"] ?? "";
            if (string.IsNullOrWhiteSpace(exentricaApiPassword))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFRevokeExpiredSpidServiceValidator", "Config : Spid.ExentricaApiPassword"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFRevokeExpiredSpidServiceValidator", "Config : Spid.Import.ConventionCodeImportBE"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFRevokeExpiredSpidServiceValidator", "Config : Spid.Import.ConventionCodeRenewImportBE"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFRevokeExpiredSpidServiceValidator", "Config : Spid.Renew.DaysBeforeExpire"));

        }
    }
}
