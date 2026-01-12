using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFRequestFiberYoloCyberSecurityDeactivationValidator : WorkflowOperationValidatorBase<DTO.FiberYoloCyberSecurityDeactivationRequest>
    {
        public override void Validate(DTO.FiberYoloCyberSecurityDeactivationRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            if (!request.IsCustomerRequest && string.IsNullOrWhiteSpace(request.Operator))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_OPERATORNOTSPECIFIED);
            }

            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(request.FiberServiceId);
            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTEXIST);
            }
        }
    }
}