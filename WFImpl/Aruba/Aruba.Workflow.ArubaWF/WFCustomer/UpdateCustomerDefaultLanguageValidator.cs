using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class UpdateCustomerDefaultLanguageValidator : WorkflowOperationValidatorBase<DTO.CustomerDefaultLanguage>
    {
        public override void Validate(DTO.CustomerDefaultLanguage body)
        {

            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DEFAULT_LANGUAGE_DATA_REQUIRED);

            if (string.IsNullOrEmpty(body.LanguageCode))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DEFAULT_LANGUAGE_DATA_REQUIRED);
            }
            
        }
    }
}
