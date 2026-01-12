using Aruba.Business.ReadModel.Blacklist;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.WebApi.Controllers.Blacklist.Validators
{
    public class GetItemsValidator : ApiControllerValidatorBase<DTO.Blacklist.GetItemsRequest>
    {
        //DELIVERY_ReadModelInterface _readModel;

        public GetItemsValidator(ApiControllerBase controller)
            : base(controller)
        {
            //_readModel = new DELIVERY_ReadModelInterface(controller.UserContext);
        }

        public override void Validate(DTO.Blacklist.GetItemsRequest input)
        {
            if (input == null)
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_REQUEST);

            if (input.PageNum < 0 || input.PageSize <= 0)
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_PAGING);

            if (input.ItemTypeID != null && !Enum.IsDefined(typeof(BlacklistItemTypes), input.ItemTypeID))
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_UNKNOWN_ITEM_TYPE);

            if (input.StatusID != null && !Enum.IsDefined(typeof(BlacklistStatuses), input.StatusID))
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_UNKNOWN_STATUS);

            if (input.EntryTypeID != null && !Enum.IsDefined(typeof(BlacklistEntryTypes), input.EntryTypeID))
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_UNKNOWN_ENTRY_TYPE);

            var properties = typeof(BlacklistItem).GetProperties().Select(p => p.Name.ToUpper());
            if (!string.IsNullOrWhiteSpace(input.SortBy) && !properties.Contains(input.SortBy.ToUpper()))
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_SORT_FIELD);

            var sortModes = new [] { "ASC", "DESC" };
            if (!string.IsNullOrWhiteSpace(input.SortMode) && !sortModes.Contains(input.SortMode.ToUpper()))
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_SORT_MODE);
        }
    }
}