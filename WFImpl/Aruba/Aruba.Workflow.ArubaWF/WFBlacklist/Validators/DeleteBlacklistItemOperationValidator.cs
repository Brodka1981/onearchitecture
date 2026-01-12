using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFBlacklist.Validators
{
    public class DeleteBlacklistItemOperationValidator : WorkflowOperationValidatorBase<DTO.Blacklist.DeleteBlacklistItemInternal>
    {
        public override void Validate(DTO.Blacklist.DeleteBlacklistItemInternal body)
        {
            var model = new CUST_ModelInterface(UserContext);

            if (body.ItemID < 0)
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_ITEM_ID_NOT_SPECIFIED);

            var item = model.GetBlacklistItemByID(body.ItemID);
            if (item.StatusID == (int)DTO.Blacklist.BlacklistStatuses.Deleted)
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_STATUS_NOT_ALLOWED.AddPar(((DTO.Blacklist.BlacklistStatuses)item.StatusID).ToString()));
        }
    }
}
