using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud
{
    public class CloudTresholdLimitAmountValidator : WorkflowOperationValidatorBase<CloudTresholdLimitAmount>
    {
        public override void Validate(CloudTresholdLimitAmount body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_TRESHOLD_LIMIT_AMOUNT_DATA_REQUIRED);

            TECHNO_CLOUD_ReadModelInterface readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            CustomerCloudDetails result = readModel.GetCloudDetailsEntity(UserContext.UserName, UserContext.IDAnagraficaTechnorail.Value);
            if (result == null || result.UserId != body.UserId)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_DOES_NOT_EXIST);
        }
    }
}
