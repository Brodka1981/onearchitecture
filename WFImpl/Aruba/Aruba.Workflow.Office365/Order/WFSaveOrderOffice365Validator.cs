using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Office365.Order
{
    public class WFSaveOrderOffice365Validator : WorkflowOperationValidatorBase<Office365OrderInternal>
    {
        public WFSaveOrderOffice365Validator() : base()
        { }
        
        public override void Validate(Office365OrderInternal body)
        {
            //No more provisioning data on order

            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365_SAVEORDER_DATA_REQUIRED);
            }

            if (body.Order == null)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365_SAVEORDER_DATA_REQUIRED);
            }
        }
    }
}