using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFOrder
{
    public class SendMailForOrderValidator : WorkflowOperationValidatorBase<DTO.SendMailForOrderInfo>
    {
     public override void Validate(DTO.SendMailForOrderInfo body)    
         {
            if (body.IDOrder == 0)
                throw new WorkflowOperationException(MessageCodesDcsOrder.VLD_DCSORDER_SEND_MAIL_PAR_NOT_VALID);
        }
    }
}
