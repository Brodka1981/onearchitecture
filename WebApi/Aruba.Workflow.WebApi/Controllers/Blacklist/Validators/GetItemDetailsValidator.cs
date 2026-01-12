using Aruba.Business.ReadModel.Blacklist;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.WebApi.Controllers.Blacklist.Validators
{
    public class GetItemDetailsValidator : ApiControllerValidatorBase<DTO.Blacklist.GetItemDetailsRequest>
    {
        //DELIVERY_ReadModelInterface _readModel;

        public GetItemDetailsValidator(ApiControllerBase controller)
            : base(controller)
        {
            //_readModel = new DELIVERY_ReadModelInterface(controller.UserContext);
        }

        public override void Validate(DTO.Blacklist.GetItemDetailsRequest input)
        {
            if (input == null)
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_INVALID_REQUEST);

            if (input.ItemID < 0)
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_ITEM_ID_NOT_SPECIFIED);
        }
    }
}