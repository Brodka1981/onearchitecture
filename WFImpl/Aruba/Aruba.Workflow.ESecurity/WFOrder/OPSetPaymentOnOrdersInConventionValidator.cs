using System.Collections.Generic;
using Aruba.Business.DTO.ESecurity;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class OPSetPaymentOnOrdersInConventionValidator : WorkflowOperationValidatorBase<SetPaymentOnOrdersInConventionParameters>
    {
        public override void Validate(SetPaymentOnOrdersInConventionParameters body)
        {
            if (body == null)
                throw new WorkflowOperationException(
                MessageCodesESecurity.ERR_PAYMENT_INVALID_DATA.AddPar(new List<string>
                {
                        $"SetPaymentOnOrdersInConventionParameters",
                        $"is null."
                }.ToArray())
            );

            if (body.ListOrdersToPay == null)
                throw new WorkflowOperationException(
                MessageCodesESecurity.ERR_PAYMENT_INVALID_DATA.AddPar(new List<string>
                {
                        $"ListOrdersToPay",
                        $"is null or empty."
                }.ToArray())
            );
        }
    }
}
