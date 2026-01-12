using Aruba.Business.DTO.Blacklist;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Utils;

namespace Aruba.Interfaces.Model.Validators.Blacklist
{
    public class BlacklistItemValidator
    {
        UserContext _userContext;
        CUST_ReadModelInterface _CUST_readModel;

        public BlacklistItemValidator(UserContext userContext)
        {
            _userContext = userContext;
            _CUST_readModel = new CUST_ReadModelInterface(userContext);
        }

        public void Validate(CreateBlacklistItemInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_REQUEST);

            if (string.IsNullOrWhiteSpace(body.Item))
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_ITEM_NOT_SPECIFIED);

            if (string.IsNullOrWhiteSpace(body.CreatedBy))
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_CREATED_BY_NOT_SPECIFIED);

            switch ((BlacklistItemTypes)body.ItemTypeID)
            {
                case BlacklistItemTypes.PhoneNumber:
                    if (!ValidationHelper.IsValidPhoneNumber(body.Item))
                        throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_PHONE_NUMBER);

                    new PhoneNumberValidator(_userContext).Validate(body.Item);

                    break;

                case BlacklistItemTypes.EMail:
                    if (!ValidationHelper.IsValidEmailAddress(body.Item))
                        throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_EMAIL);
                    break;

                case BlacklistItemTypes.IPAddress:
                    if (!ValidationHelper.IsValidIPAddress(body.Item))
                        throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_IP_ADDRESS);
                    break;

                case BlacklistItemTypes.Domain:
                    if (!ValidationHelper.IsValidDomainName(body.Item))
                        throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_HOST_NAME);
                    break;

                default:
                    throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_UNKNOWN_ITEM_TYPE);
            };

            new ItemFormatter().Format(body);
        }
    }
}
