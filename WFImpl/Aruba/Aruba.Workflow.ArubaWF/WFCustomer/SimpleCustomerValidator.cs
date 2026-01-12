using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class SimpleCustomerValidator : WorkflowOperationValidatorBase<SimpleCustomer>
    {
        public override void Validate(SimpleCustomer body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_REQUIRED);

            if (string.IsNullOrEmpty(body.Email))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_LOGIN_DATA_REQUIRED);
            }

            if (string.IsNullOrEmpty(body.Password))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_LOGIN_DATA_REQUIRED);
            }
        }
    }
}