using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.WebApi.Common.Helpers
{
    public static class PriceListElementHelper
    {
        public static void Validate_PriceListElement(DTO.PriceListElement body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELISTELEMENT_SIGNATURE_DATA_REQUIRED);
            if (string.IsNullOrEmpty(body.ProductCode))
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELISTELEMENT_PRODUCTCODE_REQUIRED);
            if (string.IsNullOrEmpty(body.PriceListCode))
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELISTELEMENT_PRICELISTCODE_REQUIRED);
        }

        public static void Validate_ProductPricing(DTO.ProductPricing productPricing)
        {
            if (productPricing.DurationPeriods <= 0)
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELISTELEMENT_PRODUCTPRICE_DURATIONPERIOD_REQUIRED);
            if (productPricing.DurationPeriods > productPricing.MaxDurationPeriods)
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELISTELEMENT_DURATIONPERIODS_GREATER_THAN_MAXDURATIONPERIODS);
            if (productPricing.PeriodTypeID <= 0)
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELISTELEMENT_PRODUCTPRICE_PERIODTYPEID_REQUIRED);
            if (productPricing.Price < 0)
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELISTELEMENT_PRODUCTPRICE_PRICE_REQUIRED);
            if (productPricing.PricingTypeID <= 0)
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELISTELEMENT_PRODUCTPRICE_PRICINGTYPEID_REQUIRED);
            if (productPricing.StatusID <= 0)
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELISTELEMENT_PRODUCTPRICE_STATUSID_REQUIRED);
            //if (!productPricing.ValidityBeginUtc.HasValue)
            //    throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELISTELEMENT_VALIDITYBEGIN_REQUIRED);
            //if (!productPricing.ValidityEndUtc.HasValue)
            //    throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELISTELEMENT_VALIDITYEND_REQUIRED);
            //if (productPricing.ValidityBeginUtc.HasValue && productPricing.ValidityEndUtc.HasValue
            //    && productPricing.ValidityBeginUtc > productPricing.ValidityEndUtc)
            //    throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELISTELEMENT_VALIDITYBEGIN_GREATER_THAN_VALIDITYEND);

            var modifiedProductPricing = productPricing as DTO.ModifiedProductPricing;
            if (modifiedProductPricing != null)
            {
                if (modifiedProductPricing.PriceListElementID <= 0)
                    throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_PRICELISTELEMENTID_REQUIRED);
            }
        }

        public static bool VerifyExistancePriceListElementsBy_PriceListCode_ProductCode_PricingType(string priceListCode, string productCode, int pricingType, COMM_ReadModelInterface readModel)
        {
            var result = false;
            var priceListElements = readModel.GetPriceListElementsBy_PriceListCode_ProductCode_PricingType(priceListCode, productCode, pricingType);

            if (priceListElements != null && priceListElements.Count > 0)
            {
                result = true;
            }

            return result;
        }

        public static bool VerifyExistance_DifferentPriceListElementsBy_PriceListCode_ProductCode_PricingType(string priceListCode, string productCode, int pricingType, int pleID, COMM_ReadModelInterface readModel)
        {
            var result = false;
            var priceListElements = readModel.GetPriceListElementsBy_PriceListCode_ProductCode_PricingType(priceListCode, productCode, pricingType);

            if (priceListElements != null && priceListElements.Count > 0)
            {
                result = priceListElements.Any(x => !x.PriceListElementID.Equals(pleID));
            }

            return result;
        }
    }
}