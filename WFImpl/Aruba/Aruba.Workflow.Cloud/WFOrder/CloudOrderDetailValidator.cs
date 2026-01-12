using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud
{
    public class CloudOrderDetailValidator : WorkflowOperationValidatorBase<CloudOrderItemDetail>
    {
        public override void Validate(Business.DTO.CloudOrderItemDetail body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ORDER_ITEM_DETAIL_DATA_REQUIRED);

        }
    }
}