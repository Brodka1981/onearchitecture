using Aruba.Business.DTO;
using System;

namespace Aruba.Workflow.Office365.Management
{
    public class OPCreateOffice365NoteValidator : WorkflowOperationValidatorBase<CreateOffice365Note>
    {
        public override void Validate(CreateOffice365Note body)
        {
            if (body == null)
            {
                throw new ArgumentException("body cannot be null");
            }

            if (string.IsNullOrWhiteSpace(body.Note))
            {
                throw new ArgumentException("Note cannot be null");
            }

            if (string.IsNullOrWhiteSpace(body.Operator))
            {
                throw new ArgumentException("Operator cannot be null");
            }

            if (body.ServiceID <= 0)
            {
                throw new ArgumentException("invalid ServiceID");
            }
        }
    }
}
