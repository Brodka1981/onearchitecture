using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFStartFiberModificationValidator : WorkflowOperationValidatorBase<DTO.StartFiberModificationRequest>
    {
        public override void Validate(DTO.StartFiberModificationRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }
        }
    }
}