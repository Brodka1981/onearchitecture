using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Model.Validators.Blacklist;
using Aruba.Interfaces.Common;

namespace Aruba.Workflow.WebApi.Controllers.Blacklist.Validators
{
    public class PostEnableItemValidator : ApiControllerValidatorBase<DTO.Blacklist.EnableBlacklistItemInternal>
    {
        UserContext _userContext;
        CUST_ReadModelInterface _readModel;

        public PostEnableItemValidator(ApiControllerBase controller)
            : base(controller)
        {
            _userContext = controller.UserContext;
            _readModel = new CUST_ReadModelInterface(controller.UserContext);
        }

        public override void Validate(DTO.Blacklist.EnableBlacklistItemInternal body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_REQUEST);

            if (body.ItemID < 0)
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_ITEM_ID_NOT_SPECIFIED);

            if (string.IsNullOrWhiteSpace(body.Description))
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_DESCRIPTION_NOT_SPECIFIED);

            if (string.IsNullOrWhiteSpace(body.CreatedBy))
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_CREATED_BY_NOT_SPECIFIED);
        }
    }
}