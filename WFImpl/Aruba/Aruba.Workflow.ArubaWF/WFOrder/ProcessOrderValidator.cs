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
    public class ProcessOrderValidator : WorkflowOperationValidatorBase<DTO.ProcessableOrder>
    {
        public override void Validate(DTO.ProcessableOrder body)
        {
            var readModelInterface = new COMM_ReadModelInterface(UserContext);

            var order = readModelInterface.GetOrderDetail(body.OrderCode);
            if (order == null || order.Status != ReadModel.Enums.OrderStatus.ToBeProcessed)
            {
                throw new WorkflowOperationException(MessageCodesOrder.ERR_UPDATE_ORDER_STATUS_FAILED);
            }
        }

    }
}
