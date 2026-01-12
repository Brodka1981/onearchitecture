using Aruba.Business.DTO.Voucher;
using Aruba.Interfaces.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Voucher
{
    public static class Utility
    {
        public static Business.DTO.Voucher.Voucher InsertVoucher(object parameter, VOUCHER_ModelInterface userContext)
        {
            var voucher = new Business.DTO.Voucher.Voucher();

            var voucherBase = parameter as VoucherGenerationBase;
            voucher = new Business.DTO.Voucher.Voucher()
            {
                Code = null,
                Description = voucherBase.Description,
                AllowOnlyValidityRangeRules = voucherBase.AllowOnlyValidityRangeRules,
                AllowOnlyCompanyRules = voucherBase.AllowOnlyCompanyRules,
                AllowOnlySalesAreaRules = voucherBase.AllowOnlySalesAreaRules,
                AllowOnlyProductFamilyRules = voucherBase.AllowOnlyProductFamilyRules,
                AllowOnlyArticleRules = voucherBase.AllowOnlyArticleRules,
                AllowOnlyPurchaseTypeRules = voucherBase.AllowOnlyPurchaseTypeRules,
                AllowOnlyMetadataRules = voucherBase.AllowOnlyMetadataRules,
                AllowPromotionalArticles = voucherBase.AllowPromotionalArticles,
                ApplyOnlyOnFirstDiscountable = voucherBase.ApplyOnlyOnFirstDiscountable,
                ValidityRangeRules = voucherBase.ValidityRangeRules,
                CompanyRules = voucherBase.CompanyRules,
                SalesAreaRules = voucherBase.SalesAreaRules,
                ProductFamilyRules = voucherBase.ProductFamilyRules,
                ArticleRules = voucherBase.ArticleRules,
                ArticlesNotAllowedRules = voucherBase.ArticlesNotAllowed,
                PurchaseTypeRules = voucherBase.PurchaseTypeRules,
                MetadataRules = voucherBase.MetadataRules,
                DiscountArticleCode = voucherBase.DiscountArticleCode,
                DiscountTypeID = voucherBase.DiscountTypeID,
                DiscountValue = voucherBase.DiscountValue,
                MinDiscountedValue = voucherBase.MinDiscountValue,
                MinDiscountedTypeID = voucherBase.MinDiscountTypeID,
                MinDiscountedThresholdActionID = voucherBase.MinDiscountThresholdActionID,
                MaxDiscountValue = voucherBase.MaxDiscountValue,
                MaxDiscountTypeID = voucherBase.MaxDiscountTypeID,
                MaxDiscountThresholdActionID = voucherBase.MaxDiscountThresholdActionID,
                MaxNumberOfUses = voucherBase.MaxNumberOfUses,
                SameLoginMaxNumberOfUses = voucherBase.SameLoginMaxNumberOfUses,
                VoucherCampaignID = voucherBase.VoucherCampaignID,
                Operator = voucherBase.Operator,
                MinFilterType = voucherBase.MinFilterType,
                MinFilterValue = voucherBase.MinFilterValue,
                MaxFilterType = voucherBase.MaxFilterType,
                MaxFilterValue = voucherBase.MaxFilterValue,
            };


            if (parameter is VoucherGeneration)
            {
                var voucherGeneration = parameter as VoucherGeneration;

                voucher.Code = voucherGeneration.Code;
                voucher.ExternalCode = voucherGeneration.ExternalCode;
            }

            userContext.InsertVoucher(voucher);

            return voucher;
        }


    }


}
