using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Office365.Controllers
{
    public class PutOffice365PasswordChangeValidator : ApiControllerValidatorBase<ChangeOffice365Password>
    {
        public PutOffice365PasswordChangeValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(ChangeOffice365Password body)
        {
            if (body == null)
                throw new System.ArgumentException("body");

            var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var technoCommReadOnly = new TECHNO_COMM_ReadModelInterface(Controller.UserContext);

            //Validate service data
            var service = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(body.ServiceID);
            if(service == null)
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_CHANGE_DOMAIN_PASSWORD_DATA_REQUIRED);

            if (service.ServiceStatusID != (int)Business.ReadModel.Enums.ServiceStatuses.Active)
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_CHANGE_DOMAIN_PASSWORD_DATA_REQUIRED);

            if (!service.OrderID.HasValue)
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_CHANGE_DOMAIN_PASSWORD_DATA_REQUIRED);

            var order = technoCommReadOnly.GetDeliveryServiceOrder(service.OrderID.Value);
            if (order == null)
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_CHANGE_DOMAIN_PASSWORD_DATA_REQUIRED);
        }
    }
}