using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFRequestFiberYoloHomeAssistanceActivationValidator : WorkflowOperationValidatorBase<DTO.FiberYoloHomeAssistanceActivationRequest>
    {
        public override void Validate(DTO.FiberYoloHomeAssistanceActivationRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            ReadModel.FiberService fiberService = deliveryReadModelInterface.GetFiberService(request.FiberServiceId);
            if (fiberService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTEXIST);
            }

            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);

            ReadModel.CustomerInfo customerInfo = custReadModelInterface.GetCustomer(fiberService.Login, fiberService.CustomerID.ToString());
            bool isBusinessCustomer = customerInfo.ContactData != null && customerInfo.ContactData.SubjectLegalTypeID != (int)ReadModel.Enums.SubjectLegalType.Individual;

            if (isBusinessCustomer)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_ORDER_YOLO_HOMEASSISTANCE_BUSINESSNOTALLOWED);
            }
        }
    }
}