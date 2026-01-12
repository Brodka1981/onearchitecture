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
    public abstract class PutOrderValidatorBase : ApiControllerValidatorBase<DTO.ModifiedOrderStatus>
    {
        private COMM_ReadModelInterface _readModel;

        public PutOrderValidatorBase(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.ModifiedOrderStatus body)
        {
            _readModel = new COMM_ReadModelInterface(base.Controller.UserContext);
            var order = _readModel.GetOrders(null, null, null, null, body.OrderCode).OrderInfoList.SingleOrDefault();

            if (order == null)
            {
                throw new WorkflowOperationException(MessageCodesOrder.VLD_ORDER_NOT_FOUND);
            }
            else if (order.BillingStatus != OrderBillingStatus.Unbilled || order.Status != OrderStatus.Inserted)
            {
                throw new WorkflowOperationException(MessageCodesOrder.VLD_ORDER_NOT_IN_STATE_UNBILLED_AND_INSERTED);
            }
        }

    }
}
