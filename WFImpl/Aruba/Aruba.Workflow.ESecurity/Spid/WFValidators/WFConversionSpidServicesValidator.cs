using System.Configuration;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.Spid.Import
{
    public class WFConversionSpidServicesValidator : WorkflowOperationValidatorBase<WFPostImportSpidServiceRequest>
    {
        public override void Validate(WFPostImportSpidServiceRequest body)
        {
            int test;
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFImportSpidServicesValidator", "WFPostImportSpidServiceRequest"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFImportSpidServicesValidator", "Config : Spid.ExentricaApiDomain"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFImportSpidServicesValidator", "Config : Spid.ExentricaApiUserName"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFImportSpidServicesValidator", "Config : Spid.ExentricaApiPassword"));

            if (!int.TryParse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"], out test))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFImportSpidServicesValidator", "Config : Spid.Renew.DaysBeforeExpire"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFImportSpidServicesValidator", "Config : Spid.Import.ConventionCodeImportBE"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFImportSpidServicesValidator", "Config : Spid.Import.ConventionCodeRenewImportBE"));

        }
    }
}
