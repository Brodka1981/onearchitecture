using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

namespace Aruba.WebApi.Connectivity.Controllers.EmptyIntervention.Validators
{
    public class CreatePinValidator : ApiControllerValidatorBase<FiberServiceEmptyInterventionCreatePinRequest>
    {
        public CreatePinValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(FiberServiceEmptyInterventionCreatePinRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_INVALIDSERVICEID);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var service = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_SERVICENOTEXIST);
            }

            if (string.IsNullOrEmpty(request.OperatorReason))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_EMPTY_REASON);
            }

            if (string.IsNullOrEmpty(request.OperatorName))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_EMPTY_OPERATOR);
            }
        }
    }
}