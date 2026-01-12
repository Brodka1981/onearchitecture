using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using System.Linq;
using Aruba.Workflow.WebApi.Common.Helpers;

namespace Aruba.Workflow.WebApi.Controllers.Sales
{
    public class PostPriceListValidator : ApiControllerValidatorBase<DTO.PriceList>
    {

        public PostPriceListValidator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public override void Validate(DTO.PriceList body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_SIGNATURE_DATA_REQUIRED);
            if (string.IsNullOrEmpty(body.PriceListCode))
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_PRICELISTCODE_REQUIRED);
            if (body.BrandCode == "")
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_BRANDID_REQUIRED);
            if (body.CompanyCode == "")
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_COMPANYID_REQUIRED);
            if (string.IsNullOrEmpty(body.CurrencyCode))
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_CURRENCYID_REQUIRED);
            if (string.IsNullOrEmpty(body.Name))
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_NAME_REQUIRED);
        }
    }

    public class PutPriceListValidator : ApiControllerValidatorBase<DTO.PriceList>
    {
        public PutPriceListValidator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public override void Validate(DTO.PriceList body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_SIGNATURE_DATA_REQUIRED);
            if (string.IsNullOrEmpty(body.PriceListCode))
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_PRICELISTCODE_REQUIRED);
            if (body.BrandCode == "")
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_BRANDID_REQUIRED);
            if (body.CompanyCode == "")
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_COMPANYID_REQUIRED);
            if (string.IsNullOrEmpty(body.CurrencyCode))
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_CURRENCYID_REQUIRED);
            if (string.IsNullOrEmpty(body.Name))
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICELIST_NAME_REQUIRED);
        }
    }

    public class PostPriceListElementValidator : ApiControllerValidatorBase<DTO.PriceListElement>
    {
        COMM_ReadModelInterface readModel;

        public PostPriceListElementValidator(ApiControllerBase controller)
            : base(controller)
        {
            readModel = new COMM_ReadModelInterface(this.Controller.UserContext);
        }

        public override void Validate(DTO.PriceListElement body)
        {
            PriceListElementHelper.Validate_PriceListElement(body);

            body.Details.ForEach((pp) =>
            {
                PriceListElementHelper.Validate_ProductPricing(pp);
                PriceListElementHelper.VerifyExistancePriceListElementsBy_PriceListCode_ProductCode_PricingType(body.PriceListCode, body.ProductCode, pp.PricingTypeID, readModel);
            });
        }
    }

    public class PutPriceListElementValidator : ApiControllerValidatorBase<DTO.ModifiedPriceListElement>
    {
        COMM_ReadModelInterface readModel;

        public PutPriceListElementValidator(ApiControllerBase controller)
            : base(controller)
        {
            readModel = new COMM_ReadModelInterface(this.Controller.UserContext);
        }

        public override void Validate(DTO.ModifiedPriceListElement body)
        {
            PriceListElementHelper.Validate_PriceListElement(body);

            body.Details.ForEach((pp) =>
            {
                PriceListElementHelper.Validate_ProductPricing(pp);
                PriceListElementHelper.VerifyExistance_DifferentPriceListElementsBy_PriceListCode_ProductCode_PricingType(body.PriceListCode, body.ProductCode, pp.PricingTypeID, pp.PriceListElementID, readModel);
            });
        }
    }

    public class DeletePriceListElementValidator : ApiControllerValidatorBase<DTO.ModifiedPriceListElement>
    {
        COMM_ReadModelInterface readModel;

        public DeletePriceListElementValidator(ApiControllerBase controller)
            : base(controller)
        {
            readModel = new COMM_ReadModelInterface(this.Controller.UserContext);
        }

        public override void Validate(DTO.ModifiedPriceListElement body)
        {
            PriceListElementHelper.Validate_PriceListElement(body);

            body.Details.ForEach((pp) =>
            {
                PriceListElementHelper.Validate_ProductPricing(pp);
                //PriceListElementHelper.VerifyExistance_DifferentPriceListElementsBy_PriceListCode_ProductCode_PricingType(body.PriceListCode, body.ProductCode, pp.PricingTypeID, pp.PriceListElementID, readModel);
            });
        }
    }

    public class PostPriceModifierRuleValidator : ApiControllerValidatorBase<DTO.PriceModifierRule>
    {

        public PostPriceModifierRuleValidator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public override void Validate(DTO.PriceModifierRule body)
        {
            PostPutPriceModifierRuleValidator.ValidatePriceModifierRule(body);
        }
    }

    public class PutPriceModifierRuleValidator : ApiControllerValidatorBase<DTO.PriceModifierRule>
    {

        public PutPriceModifierRuleValidator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public override void Validate(DTO.PriceModifierRule body)
        {
            PostPutPriceModifierRuleValidator.ValidatePriceModifierRule(body);
        }
    }

    internal class PostPutPriceModifierRuleValidator
    {
        internal static void ValidatePriceModifierRule(DTO.PriceModifierRule body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesPriceList.VLD_PRICEMODIFIERRULE_SIGNATURE_DATA_REQUIRED);
        }
    }
}