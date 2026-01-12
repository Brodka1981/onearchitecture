using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba;

namespace Aruba.Workflow.Cloud
{
    public class SetUserPasswordValidator : WorkflowOperationValidatorBase<SetUserPasswordCloud>
    {
        public override void Validate(SetUserPasswordCloud body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_SET_PASSWORD_FAILED, "Body is null");

            if (string.IsNullOrEmpty(body.Username))
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_USERNAME_REQUIRED);
            }

            if (string.IsNullOrEmpty(body.Password.GetClearTextValue()))
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_NEW_PASSWORD_REQUIRED);
            }

            if (body.Password.GetClearTextValue().Contains(" "))
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_NEW_PASSWORD_WRONG, "Password contains spaces");
            }
        }
    }
}
