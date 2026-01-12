using DTO = Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Interfaces.Notifications.Model.MessageCodes;
using System;
using RM = Aruba.Business.ReadModel;
using System.Linq;

namespace Aruba.WebApi.Cloud.Controllers.AdminCloud.Validators
{
    public class GetEndlessUsersValidator
    {
        private int? UserId { get; }
        private int? PageNum { get; }
        private int? PageSize { get; }
        private string SortBy { get; }
        private string SortMode { get; }

        public GetEndlessUsersValidator(int? userId ,int? pageNum, int? pageSize, string sortBy, string sortMode)
        {
            UserId = userId;
            PageNum = pageNum;
            PageSize = pageSize;
            SortBy = sortBy;
            SortMode = sortMode;
        }

        public void Validate()
        {
            if(!UserId.HasValue && (!PageNum.HasValue || !PageSize.HasValue))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ENDLESSUSERS_MISSING_FILTER);

            if(PageNum.HasValue && PageSize.HasValue)
            {
                if (PageNum < 1)
                    throw new WorkflowOperationException(MessageCodesGeneric.VLD_INVALID_PAGING);

                if (PageSize <= 0)
                    throw new WorkflowOperationException(MessageCodesGeneric.VLD_INVALID_PAGING);
            }

            if (!"asc".Equals(SortMode, StringComparison.InvariantCultureIgnoreCase) && !"desc".Equals(SortMode, StringComparison.InvariantCultureIgnoreCase))
                throw new WorkflowOperationException(MessageCodesGeneric.VLD_INVALID_SORT_MODE);

            var validSortFields = new string[]
            {
                nameof(RM.EndlessUser.UserID),
                nameof(RM.EndlessUser.Type),
                nameof(RM.EndlessUser.ExpirationDate)
            };

            if (!validSortFields.Contains(SortBy, StringComparer.InvariantCultureIgnoreCase))
                throw new WorkflowOperationException(MessageCodesGeneric.VLD_INVALID_SORT_FIELD
                    .AddPar(string.Join(", ", validSortFields)));
        }
    }
}