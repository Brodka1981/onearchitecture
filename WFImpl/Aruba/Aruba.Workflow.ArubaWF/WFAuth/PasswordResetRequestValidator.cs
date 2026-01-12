using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.WFAuth
{
    public class PasswordResetRequestValidator : WorkflowOperationValidatorBase<PasswordResetDetails>
    {
        public override void Validate(PasswordResetDetails body)
        {
            if (body.CustomerID <= 0)
                throw new WorkflowOperationException(MessageCodeAuth.VLD_AUTH_CUSTOMERID_GT_ZERO);
        }
    }
}
