using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFServiceNote
{
    public class InsertServiceNoteValidator : WorkflowOperationValidatorBase<DTO.DeliveryServiceNote>
    {
        public override void Validate(DTO.DeliveryServiceNote request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            ReadModel.DeliveryService service = deliveryReadModelInterface.GetDeliveryService(request.ServiceId);
            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesDelivery.VLD_DELIVERY_SERVICENOTE_COMMON_SERVICENOTEXIST);
            }
        }
    }
}