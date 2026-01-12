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
    public class RegisterCustomerHintsValidator : WorkflowOperationValidatorBase<DTO.CustomerHintsInput>
    {
        public override void Validate(DTO.CustomerHintsInput body)
        {

            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_EMAIL_DATA_REQUIRED);

            #region check: at least one input field set up
            // check at least one input field set up
            if (string.IsNullOrEmpty(body.EMail) && string.IsNullOrEmpty(body.FiscalCode) && string.IsNullOrEmpty(body.VatNumber))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_DATA_REQUIRED.AddPar(body.EMail).AddPar(body.FiscalCode).AddPar(body.VatNumber));
            }
            #endregion check: at least one input field set up

            #region check: at most one input field set up
            // check at most one input field set up, otherwise error
            string[] inputList = { body.EMail, body.FiscalCode, body.VatNumber };
            if (inputList.Count(i => !string.IsNullOrEmpty(i)) > 1)
            {
                var messageCodesCustomer = MessageCodesCustomer.VLD_CUSTOMER_TOO_MANY_INPUT_DATA;
                messageCodesCustomer.MessageParameters = inputList.Where(i => !string.IsNullOrEmpty(i)).ToList();
                throw new WorkflowOperationException(messageCodesCustomer);
            }

            #endregion check: at most one input field set up, otherwise error

        }
    }
}
