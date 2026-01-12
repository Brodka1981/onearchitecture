using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Office365.Management
{
    public class WFCreateOffice365ServiceNoteValidator : WorkflowOperationValidatorBase<CreateOffice365Note>
    {
        public override void Validate(CreateOffice365Note body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365_CREATE_SERVICE_DATA_REQUIRED);
            }

            var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var service = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(body.ServiceID);
            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365_SERVICE_NOT_FOUND);
            }
        }
    }
}
