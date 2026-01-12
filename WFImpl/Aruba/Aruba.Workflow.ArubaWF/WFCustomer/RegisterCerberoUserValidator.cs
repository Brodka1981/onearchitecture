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
    public class RegisterCerberoUserValidator : WorkflowOperationValidatorBase<DTO.CustomerWithUserData>
    {
        public override void Validate(DTO.CustomerWithUserData body)
        {
            if (body.ContactData == null || body.UserId < 0 || String.IsNullOrEmpty(body.UserName))
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_REQUIRED);

            if (body.ContactData.SubjectLegalTypeID == (int)ReadModel.Enums.SubjectLegalType.Individual)
                body.ContactData.VatNumber1 = null;
        }
    }
}
