using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class UpdateCustomerValidator : WorkflowOperationValidatorBase<DTO.CustomerInternal>
    {
        public override void Validate(DTO.CustomerInternal body)
        {
            if (body.ContactData == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_REQUIRED);
        }
    }
}
