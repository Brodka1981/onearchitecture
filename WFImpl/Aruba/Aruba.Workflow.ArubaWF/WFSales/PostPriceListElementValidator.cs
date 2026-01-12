using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Helpers;
using DTO = Aruba.Business.DTO;
using System.Linq;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.WFSales
{
    public class PostPriceListElementValidator : WorkflowOperationValidatorBase<DTO.PriceListElement>
    {
        COMM_ReadModelInterface readModel;

        public override void Validate(DTO.PriceListElement body)
        {
            readModel = new COMM_ReadModelInterface(UserContext);
            PriceListElementHelper.Validate_PriceListElement(body);
            body.Details.ForEach((pp) =>
            {
                PriceListElementHelper.Validate_ProductPricing(pp);
                if (PriceListElementHelper.VerifyExistancePriceListElementsBy_PriceListCode_ProductCode_PricingType(body.PriceListCode, body.ProductCode, pp.PricingTypeID, readModel))
                    throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELISTELEMENT_WITH_SAME_PRODUCTCODE_AND_PRICINGTYPE_ALREADY_EXISTS);
            });
        }
    }


    
}

