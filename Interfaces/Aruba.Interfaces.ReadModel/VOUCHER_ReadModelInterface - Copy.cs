using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Linq;

using Aruba.Interfaces.Common;
using Aruba.Business.ReadModel.Voucher;
using Aruba.Business.DTO.Voucher;
using Aruba.Business.DTO.Enums;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.Managment.DAL.Contexts;

namespace Aruba.Interfaces.ReadModel
{
    public class VOUCHER_ReadModelInterface : ModelInterfaceBase
    {
        ArubaVoucherReadDAL dal = new ArubaVoucherReadDAL();

        public VOUCHER_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        public VoucherDiscountResult GetVoucherDiscount(Order order)
        {
            var voucherDiscountResult = new VoucherDiscountResult
            {
                Discounts = new List<VoucherDiscountResult.VoucherDiscount>(),
            };

            var vouchers = new List<Select_Voucher_Result>();
            if (!string.IsNullOrEmpty(order.VoucherCode))
            {
                var voucher = dal.Context.Select_Voucher(order.VoucherCode).Single();

                voucherDiscountResult.Discounts.Add(new VoucherDiscountResult.VoucherDiscount 
                {
                    VoucherID = voucher.ID,
                    VoucherVersion = voucher.Version,
                });
               
                vouchers.Add(voucher);
            }

            foreach (var orderItem in order.Items)
            {
                var voucherDiscount = new VoucherDiscountResult.VoucherDiscount
                {
                    OrderItemID = orderItem.ID,
                };

                voucherDiscountResult.Discounts.Add(voucherDiscount);

                if (!string.IsNullOrEmpty(orderItem.VoucherCode))
                {
                    var voucher = vouchers.Where(v => v.Code == orderItem.VoucherCode).SingleOrDefault();
                    if (voucher == null)
                    {
                        voucher = dal.Context.Select_Voucher(orderItem.VoucherCode).Single();
                        vouchers.Add(voucher);
                    }

                    voucherDiscount.VoucherID = voucher.ID;
                    voucherDiscount.VoucherVersion = voucher.Version;
                }             
            }

            foreach (var voucher in vouchers)
            {
                var voucherDiscounts = voucherDiscountResult.Discounts.Where(d => d.VoucherID == voucher.ID).ToList();

                /* ValidityRangeRule */

                var select_VoucherValidityRangeRule_Result_List = dal.Context.Select_VoucherValidityRangeRule(voucher.ID).ToList();

                if ((voucher.AllowOnlyValidRangeRules && !select_VoucherValidityRangeRule_Result_List.Any(vrr => vrr.Allow && (vrr.ValidityBeginUtc <= DateTime.UtcNow && vrr.ValidityEndUtc >= DateTime.UtcNow))) ||
                   (!voucher.AllowOnlyValidRangeRules && select_VoucherValidityRangeRule_Result_List.Any(vrr => !vrr.Allow && (vrr.ValidityBeginUtc <= DateTime.UtcNow && vrr.ValidityEndUtc >= DateTime.UtcNow))))
                {
                    foreach (var voucherDiscount in voucherDiscounts)
                    { 
                        voucherDiscount.DiscountFailedReason = Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed;
                        voucherDiscount.DiscountMessage = "ValidityRange";
                    }
                    return voucherDiscountResult;
                }

                /* CompanyRule */

                var select_VoucherCompanyRule_Result_List = dal.Context.Select_VoucherCompanyRule(voucher.ID).ToList();

                if ((voucher.AllowOnlyCompanyRules && !select_VoucherCompanyRule_Result_List.Any(cr => cr.Allow && cr.CompanyCode == order.CompanyCode)) ||
                     (!voucher.AllowOnlyCompanyRules && select_VoucherCompanyRule_Result_List.Any(cr => !cr.Allow && cr.CompanyCode == order.CompanyCode)))
                {
                    foreach (var voucherDiscount in voucherDiscounts)
                    {
                        voucherDiscount.DiscountFailedReason = Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed;
                        voucherDiscount.DiscountMessage = "Company";
                    }
                    return voucherDiscountResult;
                }

                /* LoginRule */

                var select_VoucherLoginRule_Result_List = dal.Context.Select_VoucherLoginRule(voucher.ID).ToList();

                if ((voucher.AllowOnlyLoginRules && !select_VoucherLoginRule_Result_List.Any(lr => lr.Allow && lr.Username == order.Username && lr.CompanyCode == order.CompanyCode)) ||
                    (!voucher.AllowOnlyLoginRules && select_VoucherLoginRule_Result_List.Any(lr => !lr.Allow && lr.Username == order.Username && lr.CompanyCode == order.CompanyCode)))
                {
                    foreach (var voucherDiscount in voucherDiscounts)
                    {
                        voucherDiscount.DiscountFailedReason = Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed;
                        voucherDiscount.DiscountMessage = "Login";
                    }
                    return voucherDiscountResult;
                }

                /* SalesAreaRule */

                var select_VoucherSalesAreaRule_Result_List = dal.Context.Select_VoucherSalesAreaRule(voucher.ID).ToList();

                if ((voucher.AllowOnlySalesAreaRules && !select_VoucherSalesAreaRule_Result_List.Any(sar => sar.Allow && sar.SalesAreaCode == order.SalesAreaCode && sar.CompanyCode == order.CompanyCode)) ||
                    (!voucher.AllowOnlySalesAreaRules && select_VoucherSalesAreaRule_Result_List.Any(sar => !sar.Allow && sar.SalesAreaCode == order.SalesAreaCode && sar.CompanyCode == order.CompanyCode)))
                {
                    foreach (var voucherDiscount in voucherDiscounts)
                    {
                        voucherDiscount.DiscountFailedReason = Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed;
                        voucherDiscount.DiscountMessage = "SalesArea";
                    }
                    return voucherDiscountResult;
                }

                var select_VoucherProductFamilyRule_Result_List = dal.Context.Select_VoucherProductFamilyRule(voucher.ID).ToList();
                var select_VoucherArticleRule_Result_List = dal.Context.Select_VoucherArticleRule(voucher.ID).ToList();
                var select_VoucherPurchaseTypeRule_Result_List = dal.Context.Select_VoucherPurchaseTypeRule(voucher.ID).ToList();

                foreach (var orderItem in order.Items)
                {
                    var voucherDiscount = voucherDiscounts.Where(d=>d.OrderItemID == orderItem.ID).Single();
                
                    /* ProductTypeRule */
                    if ((voucher.AllowOnlyProductFamilyRules && !select_VoucherProductFamilyRule_Result_List.Any(pfr => pfr.Allow && pfr.ProductFamilyCode == orderItem.ProductFamilyCode && pfr.CompanyCode == order.CompanyCode)) ||
                        (!voucher.AllowOnlyProductFamilyRules && select_VoucherProductFamilyRule_Result_List.Any(pfr => !pfr.Allow && pfr.ProductFamilyCode == orderItem.ProductFamilyCode && pfr.CompanyCode == order.CompanyCode)))
                    {
                        voucherDiscount.DiscountFailedReason = Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed;
                        voucherDiscount.DiscountMessage = "ProductFamily";
                    }

                    if (voucherDiscount.DiscountFailedReason == null)
                    {
                        /* ArticleRule */
                        if ((voucher.AllowOnlyArticleRules && !select_VoucherArticleRule_Result_List.Any(ar => ar.Allow && ar.ArticleCode == orderItem.ArticleCode && ar.CompanyCode == order.CompanyCode)) ||
                            (!voucher.AllowOnlyArticleRules && select_VoucherArticleRule_Result_List.Any(ar => !ar.Allow && ar.ArticleCode == orderItem.ArticleCode && ar.CompanyCode == order.CompanyCode)))
                        {
                            voucherDiscount.DiscountFailedReason = Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed;
                            voucherDiscount.DiscountMessage = "Article";
                        }
                    }

                    if (voucherDiscount.DiscountFailedReason == null)
                    {
                        /* PurchaseTypeRule */
                        if ((voucher.AllowOnlyPurchaseTypeRules && !select_VoucherPurchaseTypeRule_Result_List.Any(ptr => ptr.Allow && ptr.PurchaseTypeID == (int)orderItem.PurchaseType)) ||
                           (!voucher.AllowOnlyPurchaseTypeRules && select_VoucherPurchaseTypeRule_Result_List.Any(ptr => !ptr.Allow && ptr.PurchaseTypeID == (int)orderItem.PurchaseType)))
                        {
                            voucherDiscount.DiscountFailedReason = Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed;
                            voucherDiscount.DiscountMessage = "PurchaseType";
                        }
                    }
                }

                if (voucherDiscountResult.Discounts.All(d=>d.DiscountFailedReason != null))
                {
                    return voucherDiscountResult;
                }                    
    
            }

            if (!string.IsNullOrEmpty(order.VoucherCode))
            {
                var voucher = vouchers.Where(v => v.Code == order.VoucherCode).Single();

                var voucherDiscount = voucherDiscountResult.Discounts.Where(d => 
                    string.IsNullOrEmpty(d.OrderItemID) && d.VoucherID == voucher.ID).Single();

                this.CalculateDiscount(voucher, voucherDiscount,
                     order.Items.Sum(oi => oi.Amount + (oi.Amount * oi.IVA)), order.CompanyCode, order.Username);
            }
            else
            {
                foreach (var discount in voucherDiscountResult.Discounts)
                {
                    var voucher = vouchers.Where(v => v.ID == discount.VoucherID).Single();

                    var orderItem = order.Items.Where(i=>i.VoucherCode == voucher.Code).Single();

                    this.CalculateDiscount(voucher, discount, orderItem.Amount + (orderItem.Amount * orderItem.IVA),
                        order.CompanyCode, order.Username);
                }
            }
           
            return voucherDiscountResult;
        }


        private  void CalculateDiscount(Select_Voucher_Result voucher, VoucherDiscountResult.VoucherDiscount voucherDiscount, decimal amount, string companyCode, string username)
        {          
            var discountAmount = 0m;
            switch (voucher.DiscountTypeID)
            {
                case (int)VoucherDiscountType.Percentage:
                    discountAmount = amount * voucher.DiscountValue;
                    break;
                case (int)VoucherDiscountType.Fixed:
                    discountAmount = voucher.DiscountValue;
                    break;
                default:
                    throw new NotImplementedException("DiscountType not implemented:" + ((VoucherDiscountType)voucher.DiscountTypeID).ToString());
            }

            if (voucher.MaxDiscountTypeID.HasValue)
            {
                var maxDiscountAmount = 0m;
                switch (voucher.MaxDiscountTypeID.Value)
                {
                    case (int)VoucherDiscountType.Percentage:
                        maxDiscountAmount = amount * voucher.MaxDiscountValue.Value;
                        break;
                    case (int)VoucherDiscountType.Fixed:
                        maxDiscountAmount = voucher.MaxDiscountValue.Value;
                        break;
                    default:
                        throw new NotImplementedException("MaxDiscountType not implemented:" + ((VoucherDiscountType)voucher.MaxDiscountTypeID).ToString());
                }

                if (discountAmount > maxDiscountAmount)
                {
                    if (!voucher.MaxDiscountThresholdActionID.HasValue || voucher.MaxDiscountThresholdActionID.Value == (int)VoucherDiscountThresholdAction.Fail)
                    {
                        voucherDiscount.DiscountFailedReason = Business.ReadModel.Enums.VoucherDiscountFailedReason.MaxDiscountExceeded;
                        voucherDiscount.DiscountMessage = "MaxDiscount: " + maxDiscountAmount;
                        return;

                    }
                    else if (voucher.MaxDiscountThresholdActionID.Value == (int)VoucherDiscountThresholdAction.Limit)
                    {
                        discountAmount = maxDiscountAmount;
                    }
                    else
                    {
                        throw new NotImplementedException("VoucherDiscountThresholdAction not implemented: " +
                            ((VoucherDiscountThresholdAction)voucher.MaxDiscountThresholdActionID).ToString());
                    }
                }
            }

            if (voucher.MinDiscountedTypeID.HasValue)
            {
                var minDiscounted = 0m;
                switch (voucher.MinDiscountedTypeID.Value)
                {
                    case (int)VoucherDiscountType.Percentage:
                        minDiscounted = amount * voucher.MinDiscountedValue.Value;
                        break;
                    case (int)VoucherDiscountType.Fixed:
                        minDiscounted = voucher.MinDiscountedValue.Value;
                        break;
                    default:
                        throw new NotImplementedException("MinDiscountedType not implemented:" +
                            ((VoucherDiscountType)voucher.MinDiscountedTypeID).ToString());
                }

                var maxDiscountAmount = (amount - minDiscounted);
                if (discountAmount > maxDiscountAmount)
                {
                    if (!voucher.MinDiscountedThresholdActionID.HasValue || voucher.MinDiscountedThresholdActionID.Value == (int)VoucherDiscountThresholdAction.Fail)
                    {
                        voucherDiscount.DiscountFailedReason = Business.ReadModel.Enums.VoucherDiscountFailedReason.MinDiscountedReached;
                        voucherDiscount.DiscountMessage = "MinDiscounted: " + minDiscounted;
                        return;
                    }
                    else if (voucher.MinDiscountedThresholdActionID.Value == (int)VoucherDiscountThresholdAction.Limit)
                    {
                        discountAmount = maxDiscountAmount;
                    }
                    else
                    {
                        throw new NotImplementedException("VoucherDiscountThresholdAction not implemented: " +
                            ((VoucherDiscountThresholdAction)voucher.MaxDiscountThresholdActionID).ToString());
                    }
                }
            }

            /*  MaxNumberOfUsesReached */

            if (voucher.SameLoginMaxNumberOfUses != null)
            {
                var voucherLoginUse = dal.Context.Select_VoucherLoginUseCount(
                     voucher.ID, companyCode, username)
                         .SingleOrDefault();

                if (voucherLoginUse != null &&
                    voucherLoginUse.CurrentNumberOfUses == voucher.SameLoginMaxNumberOfUses)
                {
                    voucherDiscount.DiscountFailedReason = Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.MaxNumberOfUsesReached;
                    voucherDiscount.DiscountMessage = "SameLoginMaxNumberOfUsesReached: " + voucher.SameLoginMaxNumberOfUses;
                    return;
                }
            }

            var voucherCurrentNumberOfUses = dal.Context.Select_VoucherUseCount(voucher.ID).Select(p => p.CurrentNumberOfUses).SingleOrDefault();
            if (voucher.MaxNumberOfUses != null && voucher.MaxNumberOfUses == voucherCurrentNumberOfUses)
            {
                voucherDiscount.DiscountFailedReason = Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.MaxNumberOfUsesReached;
                voucherDiscount.DiscountMessage = "MaxNumberOfUsesReached: " + voucher.MaxNumberOfUses;
                return;
            }

            voucherDiscount.DiscountAmount = Math.Min(discountAmount, amount);
        }

        public GetVouchersResult GetVouchers(string code, string productFamilyCode, string companyCode, bool? deleted, DateTime? createdFrom, DateTime? createdTo, int currentPage, int pageSize)
        {
            GetVouchersResult result = new GetVouchersResult();

            var totRec = new ObjectParameter("TotRec", typeof(int));
            result.Vouchers = dal.Context.Select_Vouchers(code, companyCode, deleted, createdFrom, createdTo, productFamilyCode, currentPage, pageSize, totRec)
                .Select(x => new VoucherResult()
                {
                    Code = x.Code,
                    CreatedBy = x.CreatedBy,
                    CreatedOnUtc = x.CreatedOnUtc,
                    ID = x.ID,
                    ModifiedBy = x.ModifiedBy,
                    ModifiedOnUtc = x.ModifiedOnUtc
                })
                .ToList();

            result.Count = (int)totRec.Value;
            return result;
        }

        public GetVoucherResult GetVoucher(string code)
        {

            var voucher = dal.Context.Select_Voucher(code)
                .Select(x => new GetVoucherResult()
                {
                    AllowOnlyArticleRules = x.AllowOnlyArticleRules,
                    AllowOnlyCompanyRules = x.AllowOnlyCompanyRules,
                    AllowOnlyLoginRules = x.AllowOnlyLoginRules,
                    AllowOnlyProductFamilyRules = x.AllowOnlyProductFamilyRules,
                    AllowOnlyPurchaseTypeRules = x.AllowOnlyPurchaseTypeRules,
                    AllowOnlySalesAreaRules = x.AllowOnlySalesAreaRules,
                    AllowOnlyValidRangeRules = x.AllowOnlyValidRangeRules,
                    Code = x.Code,
                    CreatedBy = x.CreatedBy,
                    CreatedOnUtc = x.CreatedOnUtc,
                    Deleted = x.Deleted,
                    DeletedBy = x.DeletedBy,
                    DeletedOnUtc = x.DeletedOnUtc,
                    DiscountArticleCode = x.DiscountArticleCode,
                    DiscountTypeID = x.DiscountTypeID,
                    DiscountValue = x.DiscountValue,
                    ID = x.ID,
                    MaxDiscountThresholdActionID = x.MaxDiscountThresholdActionID,
                    MaxDiscountTypeID = x.MaxDiscountTypeID,
                    MaxDiscountValue = x.MaxDiscountValue,
                    MaxNumberOfUses = x.MaxNumberOfUses,
                    MinDiscountedThresholdActionID = x.MinDiscountedThresholdActionID,
                    MinDiscountedTypeID = x.MinDiscountedTypeID,
                    MinDiscountedValue = x.MinDiscountedValue,
                    ModifiedBy = x.ModifiedBy,
                    ModifiedOnUtc = x.ModifiedOnUtc,
                    SameLoginMaxNumberOfUses = x.SameLoginMaxNumberOfUses,
                    Version = x.Version
                })
                .SingleOrDefault();

            voucher.ProductFamilyRules = dal.Context.Select_VoucherProductFamilyRule(voucher.ID)
                .Select(x => new ProductFamilyRule() 
                {
                    Allow = x.Allow,
                    CompanyCode = x.CompanyCode,
                    ID = x.ID,
                    ProductFamilyCode = x.ProductFamilyCode,
                    VoucherID = x.VoucherID
                })
                .ToList();

            if (voucher != null)
            { 
                voucher.CurrentNumberOfUses = dal.Context.Select_VoucherUseCount(voucher.ID).Select(p => p.CurrentNumberOfUses).SingleOrDefault();
            }
            
            return voucher;
        }


    }
}