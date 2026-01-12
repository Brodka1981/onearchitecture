using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.WebApi.Controllers.Order
{
    public class PutOrderAdminValidator : PutOrderValidatorBase
    {       
        public PutOrderAdminValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.ModifiedOrderStatus body)
        {
            var modifiedOrderStatus = (OrderStatus)body.OrderStatusID;
            if(modifiedOrderStatus != OrderStatus.Cancelled && modifiedOrderStatus != OrderStatus.ToBeProcessed)
            {
                throw new WorkflowOperationException(MessageCodesOrder.VLD_STATUS_NOT_ALLOWED);
            }

            base.Validate(body);
        }       
    }
}
