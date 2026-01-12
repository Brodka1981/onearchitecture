using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Configuration;

namespace Aruba.Workflow.ArubaWF.WFOrder
{
   public class CancelUnpaidOrderValidator : WorkflowOperationValidatorBase<DTO.CancelUnpaidOrder>
    {
       public override void Validate(DTO.CancelUnpaidOrder body)
        { 
            // checking if the UnpaidDays is greater than the one set in config

            #region check: required UnpaidDays 
           
            if (body.UnpaidDays < ConfigurationManager.AppSettings["CheckMinUnpaidDays"].ToInt(3))
            {
                throw new WorkflowOperationException(MessageCodesOrder.VLD_PARAMETER_NOT_VALID.AddPar("UnpaidDays", body.UnpaidDays));
            }

            #endregion check: required UnpaidDays
        }
    }
}
