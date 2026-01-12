using Aruba.Business.DTO;
using System;

namespace Aruba.Workflow.Office365.Management
{
    public class ChangeOffice365MicrosoftDataValidator : WorkflowOperationValidatorBase<ChangeOffice365MicrosoftData>
    {
        public override void Validate(ChangeOffice365MicrosoftData body)
        {
            if (body == null)
            {
                throw new ArgumentException("body cannot be null");
            }

            if (body.ServiceID <= 0)
            {
                throw new ArgumentException("invalid ServiceID");
            }

            if (string.IsNullOrWhiteSpace(body.Operator))
            {
                throw new ArgumentException("invalid Operator");
            }

            if (string.IsNullOrWhiteSpace(body.PartnerCenterCustomerPrimaryDomainName))
            {
                throw new ArgumentException("invalid PartnerCenterCustomerPrimaryDomainName");
            }

            if (string.IsNullOrWhiteSpace(body.PrimaryDomainName))
            {
                throw new ArgumentException("invalid PrimaryDomainName");
            }
        }
    }
}
