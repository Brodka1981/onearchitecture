using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Cloud.Controllers.FlexibleContracts.Validators
{
    public class UpdateFlexibleContractStatusValidator : ApiControllerValidatorBase<DTO.UpdateFlexibleContractStatus>
    {
        public UpdateFlexibleContractStatusValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.UpdateFlexibleContractStatus body)
        {
            if (body == null || body.UserID <= 0 || string.IsNullOrWhiteSpace(body.Action))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_FLEXIBLECONTRACT_BODY_NULL);

            DTO.FlexibleContractActions action;
            if (!Enum.TryParse(body.Action, out action))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_FLEXIBLECONTRACT_INVALID_ACTION);

            switch (action)
            {
                case DTO.FlexibleContractActions.Activate:
                    if (!body.EffectiveFromNow.GetValueOrDefault() && (body.BillingDay == null || body.BillingHour == null))
                        throw new WorkflowOperationException(MessageCodesCloud.VLD_FLEXIBLECONTRACT_BILLING_INFO_MISSING);
                    break;

                case DTO.FlexibleContractActions.Delete:
                    if (string.IsNullOrWhiteSpace(body.Reason))
                        throw new WorkflowOperationException(MessageCodesCloud.VLD_FLEXIBLECONTRACT_REASON_MISSING);
                    break;
            }

        }
    }
}