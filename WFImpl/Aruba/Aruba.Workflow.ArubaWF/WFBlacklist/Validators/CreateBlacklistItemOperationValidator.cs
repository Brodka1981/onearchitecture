using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFBlacklist.Validators
{
    public class CreateBlacklistItemOperationValidator : WorkflowOperationValidatorBase<DTO.Blacklist.CreateBlacklistItemInternal>
    {
        public override void Validate(DTO.Blacklist.CreateBlacklistItemInternal body)
        {
            var model = new CUST_ModelInterface(UserContext);

            var exist = model.GetBlackListItemExist(body.Item, body.ItemTypeID);
            if (exist)
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_ITEM_ALREADY_EXISTS);
        }
    }
}
