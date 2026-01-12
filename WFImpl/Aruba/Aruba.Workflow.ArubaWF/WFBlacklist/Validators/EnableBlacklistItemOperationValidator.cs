using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFBlacklist.Validators
{
    public class EnableBlacklistItemOperationValidator : WorkflowOperationValidatorBase<DTO.Blacklist.EnableBlacklistItemInternal>
    {
        public override void Validate(DTO.Blacklist.EnableBlacklistItemInternal body)
        {
            var model = new CUST_ModelInterface(UserContext);

            if (body.ItemID < 0)
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_ITEM_ID_NOT_SPECIFIED);

            var item = model.GetBlacklistItemByID(body.ItemID);
            if (body.Enable && item.StatusID == (int)DTO.Blacklist.BlacklistStatuses.Enabled ||
                !body.Enable && item.StatusID == (int)DTO.Blacklist.BlacklistStatuses.Disabled ||
                item.StatusID == (int)DTO.Blacklist.BlacklistStatuses.Deleted)
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_STATUS_NOT_ALLOWED.AddPar(((DTO.Blacklist.BlacklistStatuses)item.StatusID).ToString()));
        }
    }
}
