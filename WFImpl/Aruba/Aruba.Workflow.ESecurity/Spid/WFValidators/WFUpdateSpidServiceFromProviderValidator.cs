using System.Configuration;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.Spid.WFValidators
{
    public class WFUpdateSpidServiceFromProviderValidator : WorkflowOperationValidatorBase<WFUpdateSpidDataFromProviderRequest>
    {
        public override void Validate(WFUpdateSpidDataFromProviderRequest body)
        {
            int testInt;
            bool testBoolConvert;

            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFUpdateSpidServiceFromProviderValidator", "WFUpdateSpidDataFromProviderRequest"));

            if (body.IDAnagraficaTechnorail <= 0)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFUpdateSpidServiceFromProviderValidator", "IDAnagraficaTechnorail"));

            string exentricaApiDomain = ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"];
            if (string.IsNullOrWhiteSpace(exentricaApiDomain))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFUpdateSpidServiceFromProviderValidator", "Config : Spid.ExentricaApiDomain"));

            string exentricaApiUserName = ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"];
            if (string.IsNullOrWhiteSpace(exentricaApiUserName))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFUpdateSpidServiceFromProviderValidator", "Config : Spid.ExentricaApiUserName"));

            string exentricaApiPassword = ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"];
            if (string.IsNullOrWhiteSpace(exentricaApiPassword))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFUpdateSpidServiceFromProviderValidator", "Config : Spid.ExentricaApiPassword"));

            string daysBeforeExpire = ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"];
            if (string.IsNullOrWhiteSpace(daysBeforeExpire) || !int.TryParse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"], out testInt))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFUpdateSpidServiceFromProviderValidator", "Config : Spid.Renew.DaysBeforeExpire"));

            string activeActionDeleteSpid = ConfigurationManager.AppSettings["ActiveActionDeleteSpid"];
            if (string.IsNullOrWhiteSpace(activeActionDeleteSpid) 
                || !bool.TryParse(activeActionDeleteSpid, out testBoolConvert))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFUpdateSpidServiceFromProviderValidator", "Config : ActiveActionDeleteSpid"));
            
        }
    }
}
