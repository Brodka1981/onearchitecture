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
    public class UpdateCustomerPriceListValidator : WorkflowOperationValidatorBase<DTO.CustomerPriceList>
    {
        public override void Validate(DTO.CustomerPriceList body)
        {

            if (body == null)
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_EMAIL_DATA_REQUIRED);

            #region check: required, customerID, priceListID
            // check at least one input field set up
            if (string.IsNullOrEmpty(body.CustomerCode) || string.IsNullOrEmpty(body.PriceListCode))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMERPRICELIST_DATA_REQUIRED.AddPar(body.CustomerCode).AddPar(body.PriceListCode));
            }
            #endregion check: at least one input field set up
        }
    }
}
