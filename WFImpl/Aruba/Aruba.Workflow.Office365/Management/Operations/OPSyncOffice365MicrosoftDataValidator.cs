using Aruba.Business.DTO;
using System;

namespace Aruba.Workflow.Office365.Management
{
    public class OPSyncOffice365MicrosoftDataValidator : WorkflowOperationValidatorBase<SyncOffice365MicrosoftData>
    {
        public override void Validate(SyncOffice365MicrosoftData body)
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

            
        }
    }
}
