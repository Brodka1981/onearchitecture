using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFUpdateFiberRevertedSddStatusValidator : WorkflowOperationValidatorBase<DTO.UpdateFiberRevertedSddStatusRequest>
    {
        public override void Validate(DTO.UpdateFiberRevertedSddStatusRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            ReadModel.FiberServiceRevertedSddOrder revertedSddOrder = deliveryReadModelInterface.GetFiberServiceRevertedSddOrders(orderId: request.OrderId).SingleOrDefault();
            if (revertedSddOrder == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_REVERTEDSDD_STATUSUPDATE_REVERTEDSDDNOTEXIST);
            }
        }
    }
}