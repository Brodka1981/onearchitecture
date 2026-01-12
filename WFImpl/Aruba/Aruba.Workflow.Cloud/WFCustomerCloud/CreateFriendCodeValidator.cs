using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud
{
    internal class CreateFriendCodeValidator : WorkflowOperationValidatorBase<FriendCode>
    {
        public override void Validate(FriendCode body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_FRIEND_CODE_DATA_REQUIRED);

            TECHNO_CLOUD_ReadModelInterface readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            CustomerCloudDetails result = readModel.GetCloudDetailsEntity(UserContext.UserName, UserContext.IDAnagraficaTechnorail.Value);
            if (result == null || result.UserId != body.UserId)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_DOES_NOT_EXIST);
            if (result.IsTrialUser)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_CREATE_FRIEND_CODE_FOR_TRIAL_USER_FAILED);

        }
    }
}