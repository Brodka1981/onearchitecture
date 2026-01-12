using Aruba.Business.DTO.ESecurity.Request;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.Spid.SpidChangeOwnerAndType
{
   public class WFSpidChangeOwnerAnTypeValidator : WorkflowOperationValidatorBase<WFSpidChangeOwnerAndTypeRequest>
    {

        public override void Validate(WFSpidChangeOwnerAndTypeRequest body)
        {
            int test;
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidChangeOwnerAndTypeValidator", "WFSpidChangeOwnerAndTypeRequest"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidChangeOwnerAndTypeValidator", "Config : Spid.ExentricaApiDomain"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidChangeOwnerAndTypeValidator", "Config : Spid.ExentricaApiUserName"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidChangeOwnerAndTypeValidator", "Config : Spid.ExentricaApiPassword"));

            if (!int.TryParse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"],out test))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidChangeOwnerAndTypeValidator", "Config : Spid.Renew.DaysBeforeExpire"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.Import.ConventionCodeImportBE"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidChangeOwnerAndTypeValidator", "Config : Spid.Import.ConventionCodeImportBE"));

            if (string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["Spid.Import.ConventionCodeRenewImportBE"]))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFSpidChangeOwnerAndTypeValidator", "Config : Spid.Import.ConventionCodeRenewImportBE"));

        }
    }
}
