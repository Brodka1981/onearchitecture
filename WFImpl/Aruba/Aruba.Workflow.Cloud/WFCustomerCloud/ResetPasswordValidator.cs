using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud
{
    public class ResetPasswordValidator : WorkflowOperationValidatorBase<ResetPassword>
    {
        public override void Validate(ResetPassword body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_TOGGLE_SMS_TRESHOLD_LIMIT_ALERT_DATA_REQUIRED);

            TECHNO_CLOUD_ReadModelInterface readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            CustomerCloudDetails result = readModel.GetCustomerCloudDetails(body.Login, body.IdAnagrafica).GetAwaiter().GetResult();
            if (result == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_DOES_NOT_EXIST);
            }
            if (result.CloudId== 0 || result.Status == Business.ReadModel.Enums.CloudServiceState.WaitingForPayment || !result.UserId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_RESET_PASSWORD_FAILED);
            }
            if (string.IsNullOrEmpty(result.Phone) && string.IsNullOrEmpty(result.Email))
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_PHONE_OR_EMAIL_REQUIRED);
            }
        }
    }
}
