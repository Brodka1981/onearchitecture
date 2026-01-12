using System;
using System.Net;
using System.Net.Sockets;
using Aruba.Business.DTO.Blacklist;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Controllers.Blacklist.Models;
using DTO = Aruba.Business.DTO;
using Aruba.Utils;

namespace Aruba.Workflow.WebApi.Controllers.Blacklist.Validators
{
    public class ItemFormatter
    {
        public void Format(GetCheckItemRequest input)
        {
            input.Item = FormatItem((BlacklistItemTypes) input.ItemTypeID, input.Item);
        }

        public void Format(DTO.Blacklist.CreateBlacklistItemInternal body)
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