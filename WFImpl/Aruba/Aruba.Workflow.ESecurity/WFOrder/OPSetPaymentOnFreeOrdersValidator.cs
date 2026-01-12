using System.Collections.Generic;
using Aruba.Business.DTO.ESecurity;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class OPSetPaymentOnFreeOrdersValidator : WorkflowOperationValidatorBase<SetPaymentOnFreeOrdersParameters>
    {
        public override void Validate(SetPaymentOnFreeOrdersParameters body)
        {
            if (body.ListOrdersToPay == null)
                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_PAYMENT_INVALID_DATA.AddPar(new List<string>
                    {
                        $"WFSetPaymentOnOrders",
                        $"OPSetPaymentOnFreeOrdersValidator : Parameter.ListOrdersToPay is null or empty."
                    }.ToArray())
                );
        }
    }
}
