using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class CreateLoginValidator : WorkflowOperationValidatorBase<CreateLogin>
    {
        public override void Validate(CreateLogin body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_LOGIN_DATA_REQUIRED);

            TECHNO_CUST_ReadModelInterface readModel = new TECHNO_CUST_ReadModelInterface(UserContext);
            var creationDate = readModel.GetLastLoginCreationDate(body.UserName);
            if(creationDate.HasValue && creationDate.Value.AddMinutes(ConfigurationManager.AppSettings["CustomerLoginCreationDelay"].ToInt(3)) > DateTime.Now)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_LOGIN_CREATION_DELAY);
        }
    }
}
