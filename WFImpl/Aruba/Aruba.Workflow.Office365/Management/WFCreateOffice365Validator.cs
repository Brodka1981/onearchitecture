using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Office365.Management
{
    public class WFCreateOffice365Validator : WorkflowOperationValidatorBase<CreateOffice365Service>
    {
        public override void Validate(CreateOffice365Service body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365_CREATE_SERVICE_DATA_REQUIRED);
            }

            var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            if (!delivery_ReadModelInterface.CheckOffice365DomainName(body.PrimaryDomainName,body.ArticleID.Value))
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_CREATE_OFFICE365_SERVICE_DUPLICATED);
            }
        }
    }
}
