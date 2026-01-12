using Aruba.Business.DTO.Blacklist;
using Aruba.MessageBrokerSystem.Entities;
using System.Net;

namespace Aruba.Interfaces.Model.Validators.Blacklist
{
    public class ItemFormatter
    {
        public void Format(GetCheckItemRequest input)
        {
            input.Item = FormatItem((BlacklistItemTypes) input.ItemTypeID, input.Item);
        }

        public void Format(CreateBlacklistItemInternal body)
        {
            body.Item = FormatItem((BlacklistItemTypes) body.ItemTypeID, body.Item);
        }

        private string FormatItem(BlacklistItemTypes itemTypeID, string item)
        {
            switch (itemTypeID)
            {
                case BlacklistItemTypes.IPAddress:
                    IPAddress ip;
                    if (!IPAddress.TryParse(item, out ip))
                    {
                        throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_IP_ADDRESS);
                    }
                    item = ip.ToString();
                    break;
            }

            return item;
        }

    }
}