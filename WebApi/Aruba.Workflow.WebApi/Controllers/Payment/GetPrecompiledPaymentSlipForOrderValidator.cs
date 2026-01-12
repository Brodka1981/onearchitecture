using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;

using DTO = Aruba.Business.DTO;

using Aruba.Workflow.WebApi.Common.Helpers;

namespace Aruba.Workflow.WebApi.Controllers.Payment
{
    public class GetPrecompiledPaymentSlipForOrderValidator : ApiControllerValidatorBase<string>
    {
         public GetPrecompiledPaymentSlipForOrderValidator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public override void Validate(string orderId)
        {
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(this.Controller.UserContext);
            var orderTotalInfo = technoCommReadModelInterface.GetOrderTotal(orderId);

            if(this.Controller.UserContext.IDAnagraficaTechnorail != orderTotalInfo.CustomerId)
            {                
                throw new WorkflowOperationException(MessageCodesPayment.ERR_GET_PAYMENTSLIP_FOR_ORDER_NOTALLOWED_CUSTOMER.AddPar(orderId));
            }
            
        }
       
    }
}