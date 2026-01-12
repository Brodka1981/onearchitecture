using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Configuration;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFOrder
{
    public class ModifyOrderValidator : WorkflowOperationValidatorBase<DTO.ModifiedOrderStatus>
    {
        public override void Validate(DTO.ModifiedOrderStatus body)
        {
            var readModelInterface = new COMM_ReadModelInterface(UserContext);

            var order = readModelInterface.GetOrderDetail(body.OrderCode);
            if (order == null )
            {
                throw new WorkflowOperationException(MessageCodesOrder.ERR_UPDATE_ORDER_FAILED);
            } 

            switch(order.Status)
            {
                case ReadModel.Enums.OrderStatus.Inserted:
                    if (body.OrderStatusID != DTO.Enums.OrderStatus.Cancelled || body.OrderStatusID != DTO.Enums.OrderStatus.ToBeProcessed)
                    {
                        throw new WorkflowOperationException(MessageCodesOrder.ERR_UPDATE_ORDER_STATUS_FAILED);
                    }
                    break;
                case ReadModel.Enums.OrderStatus.Cancelled:
                    throw new WorkflowOperationException(MessageCodesOrder.ERR_UPDATE_ORDER_STATUS_FAILED);
                case ReadModel.Enums.OrderStatus.ToBeProcessed:
                    if (body.OrderStatusID != DTO.Enums.OrderStatus.Processing)
                    {
                        throw new WorkflowOperationException(MessageCodesOrder.ERR_UPDATE_ORDER_STATUS_FAILED);
                    }
                    break;
                case ReadModel.Enums.OrderStatus.Processing:
                    if (body.OrderStatusID != DTO.Enums.OrderStatus.Processed)
                    {
                        throw new WorkflowOperationException(MessageCodesOrder.ERR_UPDATE_ORDER_STATUS_FAILED);
                    }
                    break;
                case ReadModel.Enums.OrderStatus.Processed:
                    throw new WorkflowOperationException(MessageCodesOrder.ERR_UPDATE_ORDER_STATUS_FAILED);
                default:
                    throw new NotImplementedException("order.Status not implemented: " + order.Status);
            }

        }

    }
}
