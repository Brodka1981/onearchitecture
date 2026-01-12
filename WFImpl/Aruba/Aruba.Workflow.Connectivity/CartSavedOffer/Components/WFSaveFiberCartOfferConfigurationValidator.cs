using Aruba.MessageBrokerSystem.Entities;
using System.Text.RegularExpressions;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Connectivity.CartSavedOffer.Components
{
    public class WFSaveFiberCartOfferConfigurationValidator : WorkflowOperationValidatorBase<DTO.FiberCartOfferConfigurationSaveRequest>
    {
        public override void Validate(DTO.FiberCartOfferConfigurationSaveRequest request)
        {
            if (!string.IsNullOrEmpty(request.NotificationPhoneNumber) && !Regex.IsMatch(request.NotificationPhoneNumber, @"^\+[0-9]{7,21}$"))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CARTSAVEDOFFER_SAVECONFIG_PHONENUMBERNOTVALID);
            }

            if (!string.IsNullOrEmpty(request.NotificationEmailAddress) && !Regex.IsMatch(request.NotificationEmailAddress, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CARTSAVEDOFFER_SAVECONFIG_EMAILADDRESSNOTVALID);
            }
        }
    }
}
