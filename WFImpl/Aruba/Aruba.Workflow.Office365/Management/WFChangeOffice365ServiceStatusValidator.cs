using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Office365.Management
{
    public class WFChangeOffice365ServiceStatusValidator : WorkflowOperationValidatorBase<ChangeOffice365Status>
    {
        public override void Validate(ChangeOffice365Status body)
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

            if (body.ServiceStatusID == (int)ServiceStatuses.Active)
            {
                var sameNameServices = delivery_ReadModelInterface.GetOffice365Services(null, (int)ServiceStatuses.Active, null, service.PrimaryDomainName, null, null, null, null, null, null, null, null, service.ClassOfServiceId, null, null, null, null, null, null, null, 0, 5);
                if (sameNameServices.Count > 0)
                {
                    throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365_CANNOT_ACTIVATE_SAME_DOMAIN_NAME_AND_CLASS_OF_SERVICE);
                }
            }
        }
    }
}
