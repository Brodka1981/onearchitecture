using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFSetFiberServiceDeactivationReasonValidator : WorkflowOperationValidatorBase<DTO.SetFiberDeactivationReasonRequest>
    {
        public override void Validate(DTO.SetFiberDeactivationReasonRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTEXIST);
            }

            if (service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Deactivated)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_SETDEACTIVATIONREASON_FIBERNOTDEACTIVATED);
            }
        }
    }
}