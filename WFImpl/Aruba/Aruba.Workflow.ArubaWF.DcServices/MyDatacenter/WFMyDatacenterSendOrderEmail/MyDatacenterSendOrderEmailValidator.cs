using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class MyDatacenterSendOrderEmailValidator : WorkflowOperationValidatorBase<DTO.MyDatacenterSendOrderEmailParameters>
    {
        public override void Validate(DTO.MyDatacenterSendOrderEmailParameters body)
        {
            if (body!=null) { 
                var nullOrderIDs = body.Orders.Where(x => x.OrderID == null).Select(x => x.OrderID).ToList();
            
                if (nullOrderIDs.Count > 0)
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SEND_MAIL_PAR_NOT_VALID);
                }
            }

            
        }
    }
}
