using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFAuthentication
{
    public class PasswordResetRequestValidator : WorkflowOperationValidatorBase<DTO.PasswordResetDetailsOldArch>
    {
        public override void Validate(DTO.PasswordResetDetailsOldArch body)
        {
            if (body.CustomerID <= 0)
                throw new WorkflowOperationException(MessageCodesAuthentication.VLD_AUTHENTICATION_CUSTOMERID_GT_ZERO);
        }
    }
}
