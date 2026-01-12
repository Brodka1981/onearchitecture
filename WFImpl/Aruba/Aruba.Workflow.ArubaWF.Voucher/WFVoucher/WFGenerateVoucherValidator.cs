using Aruba.Business.DTO.Voucher;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Voucher.WFVoucher
{
    public class WFGenerateVoucherValidator : WorkflowOperationValidatorBase<VoucherGeneration>
    {
        public override void Validate(VoucherGeneration body)
        {
            if (body == null) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar(""));
            
            if (!string.IsNullOrEmpty(body.Code))
            {
                var arubaVoucherReadDAL = new ArubaVoucherReadDAL();
                if (arubaVoucherReadDAL.Context.Select_Voucher_By_Code(body.Code).Any(v=>!v.Deleted)) 
                    throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("Code already exists"));
            }

            if (body.VoucherCampaignID.HasValue)
            {
                var arubaVoucherReadDAL = new ArubaVoucherReadDAL();
                var campaign = arubaVoucherReadDAL.Context.Select_VoucherCampaign(body.VoucherCampaignID).SingleOrDefault();
                if (campaign == null)
                {
                    throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("Campaign not exist"));
                }

            }

            var baseValidator = new GenerateVoucherValidatorBase();
            baseValidator.Validate(body);
        }
    }

    public class GenerateVoucherValidatorBase : WorkflowOperationValidatorBase<VoucherGenerationBase>
    {
        public override void Validate(VoucherGenerationBase body)
        {

            if (string.IsNullOrEmpty(body.DiscountArticleCode)) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("DiscountArticleCode"));
            if (body.DiscountValue <= 0) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("DiscountValue less than or equal to zero"));

            if (body.DiscountTypeID == (int)Business.DTO.Enums.VoucherDiscountType.Percentage && body.DiscountValue > 1) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("DiscountValue greather than 1 (100%)"));


            // validity range
            if (body.ValidityRangeRules != null)
            {
                if (body.ValidityRangeRules.Any(p => p.ValidityEndUtc < DateTime.UtcNow)) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("ValidityRangeRules.ValidityEndUtc must be less than or equal to now"));
                if (body.ValidityRangeRules.Any(p => p.ValidityEndUtc < p.ValidityBeginUtc)) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("ValidityRangeRules.ValidityBeginUtc must be less than or equal to ValidityRangeRules.ValidityEndUtc"));

                if (body.ValidityRangeRules.Any(p => p.Allow) && !body.AllowOnlyValidityRangeRules)  throw new WorkflowOperationException( MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("AllowOnlyValidityRangeRules = true"));
                if (body.ValidityRangeRules.Any(p => !p.Allow) && body.AllowOnlyValidityRangeRules)  throw new WorkflowOperationException( MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("AllowOnlyValidityRangeRules = false"));
            }

            if (body.AllowOnlyValidityRangeRules)
            {
                if (body.ValidityRangeRules == null || !body.ValidityRangeRules.Any(p => p.Allow))
                {
                    throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_NEVER_VALID_ALLOW_WITHOUT_RULES.AddPar("AllowOnlyValidityRangeRules"));
                }
            }

            // companies
            if (body.CompanyRules != null)
            {
                if (body.CompanyRules.Any(p => string.IsNullOrEmpty(p.CompanyCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("CompanyRules.Code"));

                if (body.CompanyRules.Any(p => p.Allow) && !body.AllowOnlyCompanyRules)  throw new WorkflowOperationException( MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("AllowOnlyCompanyRules = true"));
                if (body.CompanyRules.Any(p => !p.Allow) && body.AllowOnlyCompanyRules)  throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("AllowOnlyCompanyRules = false"));
            }

            if (body.AllowOnlyCompanyRules)
            {
                if (body.CompanyRules == null || !body.CompanyRules.Any(p => p.Allow))
                {
                    throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_NEVER_VALID_ALLOW_WITHOUT_RULES.AddPar("AllowOnlyCompanyRules"));
                }
            }

            //product families
            if (body.ProductFamilyRules != null)
            {
                if (body.ProductFamilyRules.Any(p => string.IsNullOrEmpty(p.CompanyCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("ProductFamilyRules.Code"));
                if (body.ProductFamilyRules.Any(p => string.IsNullOrEmpty(p.ProductFamilyCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("ProductFamilyRules.ProductFamilyCode"));

                if (body.ProductFamilyRules.Any(p => p.Allow) && !body.AllowOnlyProductFamilyRules) throw new WorkflowOperationException( MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("AllowOnlyProductFamilyRules = true"));
                if (body.ProductFamilyRules.Any(p => !p.Allow) && body.AllowOnlyProductFamilyRules)  throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("AllowOnlyProductFamilyRules = false"));
            }

            if (body.AllowOnlyProductFamilyRules)
            {
                if (body.ProductFamilyRules == null || !body.ProductFamilyRules.Any(p => p.Allow))
                {
                    throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_NEVER_VALID_ALLOW_WITHOUT_RULES.AddPar("AllowOnlyProductFamilyRules"));
                }
            }

            //sales areas
            if (body.SalesAreaRules != null)
            {
                if (body.SalesAreaRules.Any(p => string.IsNullOrEmpty(p.CompanyCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("SalesAreaRules.Code"));
                if (body.SalesAreaRules.Any(p => string.IsNullOrEmpty(p.SalesAreaCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("SalesAreaRules.SalesAreaCode"));

                if (body.SalesAreaRules.Any(p => p.Allow) && !body.AllowOnlySalesAreaRules)  throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("AllowOnlySalesAreaRules = true"));
                if (body.SalesAreaRules.Any(p => !p.Allow) && body.AllowOnlySalesAreaRules)  throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("AllowOnlySalesAreaRules = false"));
            }

            if (body.AllowOnlySalesAreaRules)
            {
                if (body.SalesAreaRules == null || !body.SalesAreaRules.Any(p => p.Allow))
                {
                    throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_NEVER_VALID_ALLOW_WITHOUT_RULES.AddPar("AllowOnlySalesAreaRules"));
                }
            }

            // articles
            if (body.ArticleRules != null)
            {
                if (body.ArticleRules.Any(p => string.IsNullOrEmpty(p.CompanyCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("ArticleRules.Code"));
                if (body.ArticleRules.Any(p => string.IsNullOrEmpty(p.ArticleCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("ArticleRules.SalesAreaCode"));

                if (body.ArticleRules.Any(p => p.Allow) && !body.AllowOnlyArticleRules) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("AllowOnlyArticleRules = true"));
                if (body.ArticleRules.Any(p => !p.Allow) && body.AllowOnlyArticleRules) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("AllowOnlyArticleRules = false"));
            }

            if (body.AllowOnlyArticleRules)
            {
                if (body.ArticleRules == null || !body.ArticleRules.Any(p => p.Allow))
                {
                    throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_NEVER_VALID_ALLOW_WITHOUT_RULES.AddPar("AllowOnlyArticleRules"));
                }
            }
            
            // purchase type
            if (body.PurchaseTypeRules != null)
            {
                if (body.PurchaseTypeRules.Any(p => string.IsNullOrEmpty(p.PurchaseTypeCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("PurchaseTypeRules.PurchaseTypeCode"));

                if (body.PurchaseTypeRules.Any(p => p.Allow) && !body.AllowOnlyPurchaseTypeRules) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("AllowOnlyPurchaseTypeRules = true"));
                if (body.PurchaseTypeRules.Any(p => !p.Allow) && body.AllowOnlyPurchaseTypeRules) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("AllowOnlyPurchaseTypeRules = false"));
            }

            if (body.AllowOnlyPurchaseTypeRules)
            {
                if (body.PurchaseTypeRules == null || !body.PurchaseTypeRules.Any(p => p.Allow))
                {
                    throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_NEVER_VALID_ALLOW_WITHOUT_RULES.AddPar("AllowOnlyPurchaseTypeRules"));
                }
            }

            // metadata  
            if (body.MetadataRules != null)
            {
                if (body.MetadataRules.Any(p => string.IsNullOrEmpty(p.MetadataCode))) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("PurchaseTypeRules.MetadataCode"));

                if (body.MetadataRules.Any(p => p.Allow) && !body.AllowOnlyMetadataRules) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("AllowOnlyMetadataRules = true"));
                if (body.MetadataRules.Any(p => !p.Allow) && body.AllowOnlyMetadataRules) throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_DATA_REQUIRED.AddPar("AllowOnlyMetadataRules = false"));
            }

            if (body.AllowOnlyMetadataRules)
            {
                if (body.MetadataRules == null || !body.MetadataRules.Any(p => p.Allow))
                {
                    throw new WorkflowOperationException(MessageCodesVoucher.VLD_GENERATE_VOUCHER_NEVER_VALID_ALLOW_WITHOUT_RULES.AddPar("AllowOnlyMetadataRules"));
                }
            }

        }
    }
}
