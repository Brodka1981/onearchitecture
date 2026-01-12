using Aruba.Interfaces.Model.Validators.Blacklist;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.WebApi.Controllers.Blacklist.Validators
{
    public class PostCreateItemValidator : ApiControllerValidatorBase<DTO.Blacklist.CreateBlacklistItemInternal>
    {
        //DELIVERY_ReadModelInterface _readModel;
        CUST_ReadModelInterface _CUST_readModel;

        public PostCreateItemValidator(ApiControllerBase controller)
            : base(controller)
        {
            //_readModel = new DELIVERY_ReadModelInterface(controller.UserContext);
            _CUST_readModel = new CUST_ReadModelInterface(controller.UserContext);
        }

        public override void Validate(DTO.Blacklist.CreateBlacklistItemInternal body)
        {
            new BlacklistItemValidator(Controller.UserContext).Validate(body);

            if (string.IsNullOrWhiteSpace(body.Description))
                throw new WorkflowOperationException(MessageCodesBlacklist.VLD_BLACKLIST_DESCRIPTION_NOT_SPECIFIED);
        }
    }
}