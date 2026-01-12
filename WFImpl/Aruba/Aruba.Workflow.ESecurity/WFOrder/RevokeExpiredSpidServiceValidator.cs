using Aruba.Business.DTO;
using Aruba.Business.DTO.TECHNORAIL.ESecurity.Order;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class RevokeExpiredSpidServiceValidator : WorkflowOperationValidatorBase<RevokeSpidServices>
    {
        public override void Validate(RevokeSpidServices body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFCancelExpiredSpidServiceValidator", "Aruba.Business.DTO.CancelSpidServices"));

            if (!body.OrderPaymentDeadlineDays.HasValue)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFCancelExpiredSpidServiceValidator", "body : OrderPaymentDeadlineDays"));

            if (!body.StartingDateTime.HasValue || body.StartingDateTime.Value > DateTime.Now)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFCancelExpiredSpidServiceValidator", "body : StartingDateTime"));

            var exentricaApiDomain = ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"] ?? "";
            if (string.IsNullOrWhiteSpace(exentricaApiDomain))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFCancelExpiredSpidServiceValidator", "Config : Spid.ExentricaApiDomain"));

            var exentricaApiUserName = ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"] ?? "";
            if (string.IsNullOrWhiteSpace(exentricaApiUserName))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFCancelExpiredSpidServiceValidator", "Config : Spid.ExentricaApiUserName"));

            var exentricaApiPassword = ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"] ?? "";
            if (string.IsNullOrWhiteSpace(exentricaApiPassword))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar("WFCancelExpiredSpidServiceValidator", "Config : Spid.ExentricaApiPassword"));
        }
    }
}
