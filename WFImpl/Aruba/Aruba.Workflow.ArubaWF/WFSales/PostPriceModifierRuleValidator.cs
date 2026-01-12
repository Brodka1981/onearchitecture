using Aruba.Interfaces.ReadModel;
using DTO = Aruba.Business.DTO;
using System.Linq;
using Aruba.MessageBrokerSystem.Entities;
using System;
using Aruba.Managment.DAL.FullDAL;

namespace Aruba.Workflow.ArubaWF.WFSales
{
    public class PostPriceModifierRuleValidator : WorkflowOperationValidatorBase<DTO.PriceModifierRule>
    {
        public override void Validate(DTO.PriceModifierRule body)
        {
            var commonValidator = new CommonPutPostPriceModifierRuleValidation();
            commonValidator.Validate(body);
        }

    }

    internal class CommonPutPostPriceModifierRuleValidation 
    {
        private enum ValidationCheckType
        {
            UNIQUE_PRODUCTCODE,
            UNIQUE_PRODUCTCODE_PRICINGTYPEID,
            UNIQUE_PRODUCTCODE_PARENTPRODUCTCODE,
            UNIQUE_PRODUCTCODE_PARENTPRODUCTCATEGORY,
            UNIQUE_PRODUCTCODE_PARENTPRODUCTCODE_PARENTPRODUCTCATEGORY
        }

        readonly ArubaCommSysFullDAL _arubaCommSysFullDal = new ArubaCommSysFullDAL();

        private bool ValidateSP(DTO.PriceModifierRule body, ValidationCheckType check)
        {
            var rowId = _arubaCommSysFullDal.Context.ValidatePriceModifierRule(
                check.ToString(),body.BrandCode,body.PriceListCode, body.ProductCode, 
                body.CategoryCode, body.ParentProductCode, body.ParentCategoryCode, body.PricingTypeID).Select(x=>x).SingleOrDefault();

            return (!rowId.HasValue || (body.PriceModifierRuleID == rowId.Value));
        }

        public void Validate(DTO.PriceModifierRule body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesSales.VLD_SALES_PRICEMODIFIERRULE_DATA_REQUIRED);

            if (string.IsNullOrEmpty(body.BrandCode))
                throw new WorkflowOperationException(MessageCodesSales.VLD_PRICEMODIFIERRULE_BRANDID_REQUIRED);

            if (string.IsNullOrEmpty(body.ProductCode))
                throw new WorkflowOperationException(MessageCodesSales.VLD_PRICEMODIFIERRULE_PRODUCTCODE_REQUIRED);

            if (body.PricingTypeID.HasValue && !Enum.IsDefined(typeof(Aruba.Business.ReadModel.Enums.PricingType), body.PricingTypeID.Value))
                throw new WorkflowOperationException(MessageCodesSales.VLD_PRICEMODIFIERRULE_PRICINGTYPEIDID_REQUIRED);

            if (body.Price < 0)
                throw new WorkflowOperationException(MessageCodesSales.VLD_PRICEMODIFIERRULE_PRICE_REQUIRED);

            if (!string.IsNullOrEmpty(body.ParentProductCode) && !string.IsNullOrEmpty(body.ParentCategoryCode))
                throw new WorkflowOperationException(MessageCodesSales.VLD_PRICEMODIFIERRULE_PARENTPRODUCTCODE_INCOHERENT);

            if ((string.IsNullOrEmpty(body.ProvisioningParameterName) && !string.IsNullOrEmpty(body.ProvisioningParameterValueExpression)) ||
               (!string.IsNullOrEmpty(body.ProvisioningParameterName) && string.IsNullOrEmpty(body.ProvisioningParameterValueExpression)))
                throw new WorkflowOperationException(MessageCodesSales.VLD_PRICEMODIFIERRULE_PROVISIONINGPARAMETERVALUES_INCOHERENT);

            if (!ValidateSP(body, ValidationCheckType.UNIQUE_PRODUCTCODE))
                throw new WorkflowOperationException(MessageCodesSales.VLD_PRICEMODIFIERRULE_UNIQUE_PRODUCTCODE);

            if (!ValidateSP(body, ValidationCheckType.UNIQUE_PRODUCTCODE_PRICINGTYPEID))
                throw new WorkflowOperationException(MessageCodesSales.VLD_PRICEMODIFIERRULE_UNIQUE_PRODUCTCODE_PRICINGTYPEID);

            if (!ValidateSP(body, ValidationCheckType.UNIQUE_PRODUCTCODE_PARENTPRODUCTCODE))
                throw new WorkflowOperationException(MessageCodesSales.VLD_PRICEMODIFIERRULE_UNIQUE_PRODUCTCODE_PARENTPRODUCTCODE);

            if (!ValidateSP(body, ValidationCheckType.UNIQUE_PRODUCTCODE_PARENTPRODUCTCATEGORY))
                throw new WorkflowOperationException(MessageCodesSales.VLD_PRICEMODIFIERRULE_UNIQUE_PRODUCTCODE_PARENTPRODUCTCATEGORY);

            if (!ValidateSP(body, ValidationCheckType.UNIQUE_PRODUCTCODE_PARENTPRODUCTCODE_PARENTPRODUCTCATEGORY))
                throw new WorkflowOperationException(MessageCodesSales.VLD_PRICEMODIFIERRULE_UNIQUE_PRODUCTCODE_PARENTPRODUCTCODE_PARENTPRODUCTCATEGORY);
        }
    }
}


