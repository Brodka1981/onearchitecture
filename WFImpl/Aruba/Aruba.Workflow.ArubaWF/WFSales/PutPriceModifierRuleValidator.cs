using Aruba.Interfaces.ReadModel;
using DTO = Aruba.Business.DTO;
using System.Linq;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.WFSales
{
    public class PutPriceModifierRuleValidator : WorkflowOperationValidatorBase<DTO.PriceModifierRule>
    {
        public override void Validate(DTO.PriceModifierRule body)
        {
            var commonValidator = new CommonPutPostPriceModifierRuleValidation();
            commonValidator.Validate(body);

            if (body.PriceModifierRuleID < 0)
            {
                throw new WorkflowOperationException(MessageCodesSales.ERR_SALES_PUTPRICEMODIFIERRULE_DATA_NOT_VALID.AddPar(body.PriceModifierRuleID));
            }

        }
    }
    
}


