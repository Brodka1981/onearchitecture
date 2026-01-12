using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba;

namespace Aruba.Workflow.Cloud
{
    public class ChangePasswordValidator : WorkflowOperationValidatorBase<ChangePassword>
    {
        public override void Validate(ChangePassword body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_CHANGE_PASSWORD_FAILED);

            if (string.IsNullOrEmpty(body.CurrentPassword.GetClearTextValue()))
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_CURRENT_PASSWORD_REQUIRED);
            }

            if (string.IsNullOrEmpty(body.Password.GetClearTextValue()))
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_NEW_PASSWORD_REQUIRED);

            }

            TECHNO_CLOUD_ReadModelInterface readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            CustomerCloudDetails result = readModel.GetCustomerCloudDetails(body.Login, body.IdAnagrafica).GetAwaiter().GetResult();
            if (result == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_DOES_NOT_EXIST);
            }
            if (result.CloudId == 0 || result.Status == Business.ReadModel.Enums.CloudServiceState.WaitingForPayment || !result.UserId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_CHANGE_PASSWORD_FAILED);
            }
            if (string.IsNullOrEmpty(result.Phone) && string.IsNullOrEmpty(result.Email))
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_PHONE_OR_EMAIL_REQUIRED);
            }
        }
    }
}
