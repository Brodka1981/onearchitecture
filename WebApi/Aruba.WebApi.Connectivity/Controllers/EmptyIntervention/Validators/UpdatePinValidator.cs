using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;

namespace Aruba.WebApi.Connectivity.Controllers.EmptyIntervention.Validators
{
    public class UpdatePinValidator : ApiControllerValidatorBase<FiberServiceEmptyInterventionUpdatePinRequest>
    {
        public UpdatePinValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(FiberServiceEmptyInterventionUpdatePinRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_GENERIC_INVALIDREQUEST);
            }

            if (request.Id < 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_INVALIDID);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var emptyIntervention = deliveryReadModelInterface.FiberServiceEmptyInterventionGetPins(fiberServiceEmptyInterventionId: request.Id);
            if (emptyIntervention == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_EMPTYINTERVENTIONNOTEXIST);
            }

            if (string.IsNullOrEmpty(request.OperatorReason))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_EMPTY_REASON);
            }

            if (string.IsNullOrEmpty(request.OperatorName))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_EMPTY_OPERATOR);
            }

            if (!Enum.IsDefined(typeof(FiberServiceEmptyInterventionPinStatuses), request.Status))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_EMPTYINTERVENTION_INVALIDSTATUS);
            }
        }
    }
}