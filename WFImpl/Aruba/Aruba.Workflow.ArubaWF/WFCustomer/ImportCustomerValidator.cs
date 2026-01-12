using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class ImportCustomerValidator : WorkflowOperationValidatorBase<DTO.ImportedCustomerInternal>
    {
        public override void Validate(DTO.ImportedCustomerInternal body)
        {
            if (body.ContactData == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_REQUIRED);

            if (body.ContactData.SubjectLegalTypeID == (int)ReadModel.Enums.SubjectLegalType.Individual)
                body.ContactData.VatNumber1 = null;
        }
    }
}
