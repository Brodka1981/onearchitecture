using Aruba.Business.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class PostCreditCardPaymentValidator : WorkflowOperationValidatorBase<CreditCardPaymentInternal>
    {
        public override void Validate(CreditCardPaymentInternal body)
        {
        }

        public void ValidateEx(CreditCardPaymentInternal body, int? companyID)
        {

        }
    }
}
