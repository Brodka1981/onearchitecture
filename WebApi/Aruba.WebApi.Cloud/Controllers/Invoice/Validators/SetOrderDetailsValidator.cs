using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Cloud.Controllers.FlexibleContracts.Validators
{
    public class SetOrderDetailsValidator : ApiControllerValidatorBase<DTO.SetOrderDetailsRequest>
    {
        public SetOrderDetailsValidator(ApiControllerBase controller) : base(controller)
        { }

        public override void Validate(DTO.SetOrderDetailsRequest body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETORDERDETAILS_BODY_NULL);

            var rm = new TECHNO_CLOUD_ReadModelInterface(Controller.UserContext);
            var cloudComputing = rm.GetCloudComputingByOrderID(body.OrderID);
            if (cloudComputing.UserID != body.UserID)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_SETORDERDETAILS_INVALID_ORDER_USER);
            }
        }
    }
}