using Aruba.Business.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class DeleteCreditCardValidator : WorkflowOperationValidatorBase<DeleteCreditCardInternal>
    {
        public override void Validate(DeleteCreditCardInternal body)
        {
        }

        public void ValidateEx(DeleteCreditCardInternal body, int? companyID)
        {

        }
    }
}
