using Aruba.Business.ReadModel;
using System;

namespace Aruba.Workflow.ArubaWF.WFAutoRenew
{
    public class WFAutoRenewOrderValidator : WorkflowOperationValidatorBase<GetOrdersToRenewResult>
    {
        public override void Validate(GetOrdersToRenewResult body)
        {
            if (body.ServiceAutoRenewConfig == null)
                throw new ArgumentException("ServiceAutoRenewConfig");

            if (string.IsNullOrWhiteSpace(body.ServiceAutoRenewConfig.NomeTabCollegamento))
                throw new ArgumentException("ServiceAutoRenewConfig.NomeTabCollegamento");

            if (body.ServiceAutoRenewConfig.SaveOrder == null)
                throw new ArgumentException("ServiceAutoRenewConfig.SaveOrder");

            if (body.ServiceAutoRenewConfig.ServiceType == Business.ReadModel.Enums.ServiceType.Unknown)
                throw new ArgumentException("ServiceAutoRenewConfig.ServiceType");

            if (body.ServiceAutoRenewConfig.ServiziAddebitiAutomaticiConfig == Business.ReadModel.Enums.ServiziAddebitiAutomaticiConfig.Unknown)
                throw new ArgumentException("ServiceAutoRenewConfig.ServiziAddebitiAutomaticiConfig");
        }
    }
}
