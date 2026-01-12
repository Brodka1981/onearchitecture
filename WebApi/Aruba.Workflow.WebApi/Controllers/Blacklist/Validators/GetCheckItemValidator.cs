using Aruba.Business.ReadModel.Blacklist;
using Aruba.Interfaces.Model.Validators.Blacklist;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Utils;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.WebApi.Controllers.Blacklist.Validators
{
    public class GetCheckItemValidator : ApiControllerValidatorBase<DTO.Blacklist.GetCheckItemRequest>
    {
        //DELIVERY_ReadModelInterface _readModel;
        CUST_ReadModelInterface _CUST_readModel;

        public GetCheckItemValidator(ApiControllerBase controller)
            : base(controller)
        {
            //_readModel = new DELIVERY_ReadModelInterface(controller.UserContext);
            _CUST_readModel = new CUST_ReadModelInterface(controller.UserContext);
        }

        public override void Validate(DTO.Blacklist.GetCheckItemRequest input)
        {
            if (input == null)
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_REQUEST);

            if (string.IsNullOrWhiteSpace(input.Item))
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_ITEM_NOT_SPECIFIED);

            switch((BlacklistItemTypes)input.ItemTypeID)
            {
                case BlacklistItemTypes.PhoneNumber:
                    if (!ValidationHelper.IsValidPhoneNumber(input.Item))
                        throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_PHONE_NUMBER);

                    new PhoneNumberValidator(Controller.UserContext).Validate(input.Item);
                    
                    break;

                case BlacklistItemTypes.EMail:
                    if (!ValidationHelper.IsValidEmailAddress(input.Item))
                        throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_EMAIL);
                    break;

                case BlacklistItemTypes.IPAddress:
                    if (!ValidationHelper.IsValidIPAddress(input.Item))
                        throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_IP_ADDRESS);
                    break;

                case BlacklistItemTypes.Domain:
                    if (!ValidationHelper.IsValidDomainName(input.Item))
                        throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_HOST_NAME);
                    break;

                default:
                    throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_UNKNOWN_ITEM_TYPE);
            };

            new ItemFormatter().Format(input);
        }
    }
}