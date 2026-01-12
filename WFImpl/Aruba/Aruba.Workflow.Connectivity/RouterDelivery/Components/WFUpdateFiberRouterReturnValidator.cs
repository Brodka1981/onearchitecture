using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFUpdateFiberRouterReturnValidator : WorkflowOperationValidatorBase<DTO.UpdateFiberRouterReturnRequest>
    {
        public override void Validate(DTO.UpdateFiberRouterReturnRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            ReadModel.FiberServiceRouterReturn routerReturn = deliveryReadModelInterface.GetFiberServiceRouterReturn(request.RouterReturnId);
            if (routerReturn == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ROUTERRETURN_RETURNUPDATE_RETURNNOTEXIST);
            }

            if (routerReturn.ChangeNumber != request.ChangeNumber)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ROUTERRETURN_RETURNUPDATE_INVALIDCHANGENUMBER);
            }
        }
    }
}