using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Helpers;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFSales
{
    public class DeletePriceListElementValidator : WorkflowOperationValidatorBase<DTO.ModifiedPriceListElement>
    {
        COMM_ReadModelInterface readModel;

        public override void Validate(DTO.ModifiedPriceListElement body)
        {
            readModel = new COMM_ReadModelInterface(UserContext);
            PriceListElementHelper.Validate_PriceListElement(body);
            body.Details.ForEach((pp) =>
            {
                PriceListElementHelper.Validate_ProductPricing(pp);
                if (PriceListElementHelper.VerifyExistance_DifferentPriceListElementsBy_PriceListCode_ProductCode_PricingType(body.PriceListCode, body.ProductCode, pp.PricingTypeID, pp.PriceListElementID, readModel))
                    throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELISTELEMENT_WITH_SAME_PRODUCTCODE_AND_PRICINGTYPE_ALREADY_EXISTS);
            });

        }
    }
}
