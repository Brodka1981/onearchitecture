using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class UpdatePreferencesValidator : WorkflowOperationValidatorBase<DTO.CustomerPreferences>
    {
        public override void Validate(DTO.CustomerPreferences body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_PREFERENCES_DATA_REQUIRED);
            if (string.IsNullOrEmpty(body.CustomerCode))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_PREFERENCES_CUSTOMER_ID_GT_ZERO);
        }
    }
}
