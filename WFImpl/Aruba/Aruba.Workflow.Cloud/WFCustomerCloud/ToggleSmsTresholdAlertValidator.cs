using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud
{
    public class ToggleSmsTresholdAlertValidator : WorkflowOperationValidatorBase<ToggleSmsTresholdLimitAlert>
    {
        public override void Validate(ToggleSmsTresholdLimitAlert body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_TOGGLE_SMS_TRESHOLD_LIMIT_ALERT_DATA_REQUIRED);

            TECHNO_CLOUD_ReadModelInterface readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            CustomerCloudDetails result = readModel.GetCloudDetailsEntity(UserContext.UserName, UserContext.IDAnagraficaTechnorail.Value);
            if (result == null || result.CloudId != body.CloudId)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_DOES_NOT_EXIST);
        }
    }
}
