using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Transactions;

using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.Managment.DAL.FullDAL;
using Newtonsoft.Json;

namespace Aruba.Interfaces.Model
{
    public class VOUCHER_ModelInterface : ModelInterfaceBase
    {
        ArubaVoucherFullDAL dal = new ArubaVoucherFullDAL();

        public VOUCHER_ModelInterface(UserContext userContext)
            : base(userContext)
        {          
        }

        public int InsertOrUpdateVoucher(Voucher voucher)
        {
            var voucherID = default(int);

            var voucherJSON = default(string);

            var voucherOld = dal.Context.Select_Voucher(voucher.Code).SingleOrDefault();
            if (voucherOld != null)
            {
                var validityRangeRulesOld = dal.Context.Select_VoucherValidityRangeRule(voucherOld.ID).ToList();
                var companyRulesOld = dal.Context.Select_VoucherCompanyRule(voucherOld.ID).ToList();
                var loginRulesOld = dal.Context.Select_VoucherLoginRule(voucherOld.ID).ToList();
                var salesAreaRulesOld = dal.Context.Select_VoucherSalesAreaRule(voucherOld.ID).ToList();
                var productFamilyRulesOld = dal.Context.Select_VoucherProductFamilyRule(voucherOld.ID).ToList();
                var articleRulesOld = dal.Context.Select_VoucherArticleRule(voucherOld.ID).ToList();
                var purchaseTypeRulesOld = dal.Context.Select_VoucherPurchaseTypeRule(voucherOld.ID).ToList();

                voucherJSON = JsonConvert.SerializeObject(new
                {
                    Voucher = voucherOld,
                    VoucherValidityRangeRules = validityRangeRulesOld,
                    VoucherCompanyRules = companyRulesOld,
                    VoucherLoginRules = loginRulesOld,
                    VoucherSalesAreaRules = salesAreaRulesOld,
                    VoucherProductFamilyRules = productFamilyRulesOld,
                    VoucherArticleRules = articleRulesOld,
                    VoucherPurchaseTypeRules = purchaseTypeRulesOld 
                });
            }

            using (var dbTransaction = dal.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
            {
                var voucherID_ObjectParameter = new ObjectParameter("ID", typeof(int));

                dal.Context.InsertOrUpdate_Voucher(voucher.Code, voucher.ExternalCode, voucher.DiscountArticleCode, voucher.DiscountTypeID, voucher.DiscountValue,
                    voucher.MaxDiscountTypeID, voucher.MaxDiscountValue, voucher.MaxDiscountThresholdActionID, voucher.MinDiscountedTypeID, 
                    voucher.MinDiscountedValue, voucher.MinDiscountedThresholdActionID, voucher.SameLoginMaxNumberOfUses, voucher.MaxNumberOfUses,
                    voucher.AllowOnlyValidRangeRules, voucher.AllowOnlyCompanyRules, voucher.AllowOnlyLoginRules, 
                    voucher.AllowOnlySalesAreaRules, voucher.AllowOnlyProductFamilyRules, voucher.AllowOnlyArticleRules, voucher.AllowOnlyPurchaseTypeRules, 
                    DateTime.UtcNow, UserContext.UserName, voucherID_ObjectParameter);

                voucherID = (int)voucherID_ObjectParameter.Value;
                
                if (voucher.ValidityRangeRules != null)
                {
                    if (voucherOld != null)
                    {
                        dal.Context.Delete_VoucherValidityRangeRule(voucherID);
                    }

                    var voucherValidityRangeRuleID_ObjectParameter = new ObjectParameter("ID", typeof(int));
                    foreach (var validityRangeRule in voucher.ValidityRangeRules)
                    {
                        dal.Context.Insert_VoucherValidityRangeRule(voucherID, validityRangeRule.ValidityBeginUtc, validityRangeRule.ValidityEndUtc,
                            validityRangeRule.Allow, voucherValidityRangeRuleID_ObjectParameter);
                    }                   
                }

                if (voucher.CompanyRules != null)
                {
                    dal.Context.Delete_VoucherCompanyRule(voucherID);

                    var voucherCompanyRuleID_ObjectParameter = new ObjectParameter("ID", typeof(int));
                    foreach (var companyRule in voucher.CompanyRules)
                    {
                        dal.Context.Insert_VoucherCompanyRule(voucherID, companyRule.CompanyCode, companyRule.Allow,
                            voucherCompanyRuleID_ObjectParameter);
                    }
                }

                if (voucher.LoginRules != null)
                {
                    if (voucherOld != null)
                    {
                        dal.Context.Delete_VoucherLoginRule(voucherID);
                    }

                    var loginRuleID_ObjectParameter = new ObjectParameter("ID", typeof(int));
                    foreach (var loginRule in voucher.LoginRules)
                    {
                        dal.Context.Insert_VoucherLoginRule(voucherID, loginRule.CompanyCode, loginRule.Username, loginRule.Allow,
                            loginRuleID_ObjectParameter);
                    }
                }

                if (voucher.SalesAreaRules != null)
                {
                    if (voucherOld != null)
                    {
                        dal.Context.Delete_VoucherSalesAreaRule(voucherID);
                    }

                    var salesAreaRuleID_ObjectParameter = new ObjectParameter("ID", typeof(int));
                    foreach (var salesAreaRule in voucher.SalesAreaRules)
                    {
                        dal.Context.Insert_VoucherSalesAreaRule(voucherID, salesAreaRule.CompanyCode, salesAreaRule.SalesAreaCode,
                            salesAreaRule.Allow, salesAreaRuleID_ObjectParameter);
                    }
                }

                if (voucher.ProductFamilyRules != null)
                {
                    if (voucherOld != null)
                    {
                        dal.Context.Delete_VoucherProductFamilyRule(voucherID);
                    }

                    var productTypeRuleID_ObjectParameter = new ObjectParameter("ID", typeof(int));
                    foreach (var productTypeRule in voucher.ProductFamilyRules)
                    {
                        dal.Context.Insert_VoucherProductFamilyRule(voucherID, productTypeRule.CompanyCode, productTypeRule.ProductFamilyCode,
                            productTypeRule.Allow, productTypeRuleID_ObjectParameter);
                    }
                }

                if (voucher.ArticleRules != null)
                {
                    if (voucherOld != null)
                    {
                        dal.Context.Delete_VoucherArticleRule(voucherID);
                    }

                    var articleRuleID_ObjectParameter = new ObjectParameter("ID", typeof(int));
                    foreach (var articleRule in voucher.ArticleRules)
                    {
                        dal.Context.Insert_VoucherArticleRule(voucherID, articleRule.CompanyCode, articleRule.ArticleCode,
                            articleRule.Allow, articleRuleID_ObjectParameter);
                    }
                }

                if (voucher.PurchaseTypeRules != null)
                {
                    if (voucherOld != null)
                    {
                        dal.Context.Delete_VoucherPurchaseTypeRule(voucherID);
                    }

                    var purchaseTypeRuleID_ObjectParameter = new ObjectParameter("ID", typeof(int));
                    foreach (var purchaseTypeRule in voucher.PurchaseTypeRules)
                    {
                        dal.Context.Insert_VoucherPurchaseTypeRule(voucherID, purchaseTypeRule.PurchaseTypeID,
                            purchaseTypeRule.Allow, purchaseTypeRuleID_ObjectParameter);
                    }
                }

                if (voucherOld != null)
                {
                    var voucherHistoryID_ObjectParameter = new ObjectParameter("ID", typeof(int));

                    dal.Context.Insert_VoucherHistory(voucherID, voucherJSON, 
                        DateTime.UtcNow, UserContext.UserName, voucherHistoryID_ObjectParameter);
                }


                dbTransaction.Commit();
            }

            return voucherID;
        }
       

        public void DeleteVoucher(string voucherCode)
        {
            dal.Context.Delete_Voucher(voucherCode, DateTime.UtcNow, UserContext.UserName);
        }


        public VoucherDiscountUsedResult CreateVoucherDiscountUsed(VoucherDiscountUsed voucherDiscountUsed)
        {
            var voucherDiscountUsedResult = new VoucherDiscountUsedResult
            {
                VoucherUses = new List<VoucherDiscountUsedResult.VoucherUse>(),
            };

            var voucher_ReadModelInterface = new VOUCHER_ReadModelInterface(this.UserContext);

            var voucherDiscountResult = voucher_ReadModelInterface.GetVoucherDiscount(voucherDiscountUsed.Order);
            

            /* MaxNumberOfUsesReached */

            if (!string.IsNullOrEmpty(voucherDiscountUsed.Order.VoucherCode))
            {
                var discount = voucherDiscountResult.Discounts.Where(d=> string.IsNullOrEmpty(d.OrderItemID)).Single();
                if (discount.DiscountFailedReason != null)
                {
                    switch (discount.DiscountFailedReason)
                    {
                        case Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.MaxNumberOfUsesReached:
                            voucherDiscountUsedResult.VoucherUses.Add(new VoucherDiscountUsedResult.VoucherUse 
                            {
                                 VoucherID = discount.VoucherID.Value,

                                 DiscountUsedFailedReason = Aruba.Business.ReadModel.Enums.VoucherUsedFailedReason.MaxNumberOfUsesReached,
                                 DiscountUsedMessage = discount.DiscountMessage,
                            });
                            return voucherDiscountUsedResult;
                        default:
                            throw new ApplicationException();
                    }
                }
            }
            else 
            {
                foreach (var discount in voucherDiscountResult.Discounts)
                {
                    if (discount.DiscountFailedReason != null)
                    {
                        switch (discount.DiscountFailedReason)
                        {
                            case Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed:
                                break;
                            case Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.MaxNumberOfUsesReached:
                                voucherDiscountUsedResult.VoucherUses.Add(new VoucherDiscountUsedResult.VoucherUse
                                {
                                    VoucherID = discount.VoucherID.Value,

                                    DiscountUsedFailedReason = Aruba.Business.ReadModel.Enums.VoucherUsedFailedReason.MaxNumberOfUsesReached,
                                    DiscountUsedMessage = discount.DiscountMessage,

                                    OrderItemID = discount.OrderItemID,
                                });
                                break;
                            default:
                                throw new ApplicationException();
                        }
                    }
                }

                if (voucherDiscountUsedResult.VoucherUses.Any(oid => !string.IsNullOrEmpty(oid.OrderItemID) &&
                    oid.DiscountUsedFailedReason == Aruba.Business.ReadModel.Enums.VoucherUsedFailedReason.MaxNumberOfUsesReached))
                {
                    return voucherDiscountUsedResult;
                }
            }


            /*  VersionChanged */

            if (!string.IsNullOrEmpty(voucherDiscountUsed.Order.VoucherCode))
            {
                var discount = voucherDiscountResult.Discounts.Where(d => string.IsNullOrEmpty(d.OrderItemID)).Single();
                if (discount.VoucherVersion != voucherDiscountUsed.Order.VoucherVersion)
                {
                    voucherDiscountUsedResult.VoucherUses.Add(new VoucherDiscountUsedResult.VoucherUse
                    {
                        VoucherID = discount.VoucherID.Value,

                        DiscountUsedFailedReason = Aruba.Business.ReadModel.Enums.VoucherUsedFailedReason.VersionChanged,
                        DiscountUsedMessage = "Version: " + discount.VoucherVersion,
                    });
                    return voucherDiscountUsedResult;
                }
            }
            else
            {
                foreach (var discount in voucherDiscountResult.Discounts)
                {
                    var orderItem = voucherDiscountUsed.Order.Items.Where(i=>i.ID ==discount.OrderItemID).SingleOrDefault();
                    if (orderItem != null)
                    {
                        if (discount.VoucherVersion != orderItem.VoucherVersion)
                        {
                            voucherDiscountUsedResult.VoucherUses.Add(new VoucherDiscountUsedResult.VoucherUse
                            {
                                VoucherID = discount.VoucherID.Value,

                                DiscountUsedFailedReason = Aruba.Business.ReadModel.Enums.VoucherUsedFailedReason.VersionChanged,
                                DiscountUsedMessage = "Version: " + discount.VoucherVersion,

                                OrderItemID = discount.OrderItemID,
                            });
                        }
                    }
                }

                if (voucherDiscountUsedResult.VoucherUses.Any(oid => !string.IsNullOrEmpty(oid.OrderItemID) &&
                    oid.DiscountUsedFailedReason == Aruba.Business.ReadModel.Enums.VoucherUsedFailedReason.VersionChanged))
                {
                    return voucherDiscountUsedResult;
                }
            }


            /* use */

            if (!string.IsNullOrEmpty(voucherDiscountUsed.Order.VoucherCode))
            {
                var orderdDiscount = voucherDiscountResult.Discounts
                    .Where(d=> string.IsNullOrEmpty(d.OrderItemID))
                    .Single();
                
                voucherDiscountUsedResult.VoucherUses.Add( 
                    this.InsertUse(orderdDiscount.VoucherID.Value, voucherDiscountResult,  voucherDiscountUsed));
            }
            else
            {
                 var voucherIDs = voucherDiscountResult.Discounts
                    .Where(d=>d.VoucherID != null)
                    .Select(d=>d.VoucherID.Value)
                    .Distinct();

                foreach (var voucherID in voucherIDs)
                {
                    voucherDiscountUsedResult.VoucherUses.Add(
                        this.InsertUse(voucherID, voucherDiscountResult, voucherDiscountUsed));
                }
            }
        
            return voucherDiscountUsedResult;
        }

        private VoucherDiscountUsedResult.VoucherUse InsertUse(int voucherID , VoucherDiscountResult voucherDiscountResult, VoucherDiscountUsed voucherDiscountUsed)
        {
            var voucherUse = new VoucherDiscountUsedResult.VoucherUse
            {
                VoucherID = voucherID,
                UseID = Guid.NewGuid(),
            };

            dal.Context.InsertOrUpdate_VoucherUseCount(Guid.NewGuid(), voucherID);

            dal.Context.InsertOrUpdate_VoucherLoginUseCount(Guid.NewGuid(), voucherID, voucherDiscountUsed.Order.CompanyCode, voucherDiscountUsed.Order.Username);

            dal.Context.Insert_VoucherUse(voucherUse.UseID, voucherID, voucherDiscountUsed.Order.CompanyCode,
                voucherDiscountUsed.Order.Username, voucherDiscountUsed.Order.SalesAreaCode, voucherDiscountUsed.Order.Code,
                DateTime.UtcNow);

            var orderItemDiscounts = voucherDiscountResult.Discounts
                .Where(oid => oid.DiscountFailedReason == null && !string.IsNullOrEmpty(oid.OrderItemID)).ToList();

            if (string.IsNullOrEmpty(voucherDiscountUsed.Order.VoucherCode))
            {
                orderItemDiscounts = orderItemDiscounts.Where(oid => oid.VoucherID == voucherID).ToList();
            }

            foreach (var orderItemDiscount in orderItemDiscounts)
            {
                var orderItem = voucherDiscountUsed.Order.Items
                    .Where(i => i.ID == orderItemDiscount.OrderItemID).SingleOrDefault();

                //if (orderItem != null)
                //{
                    dal.Context.Insert_VoucherUseItem(Guid.NewGuid(), voucherUse.UseID, orderItem.ArticleCode,
                        orderItem.ProductFamilyCode, (int)orderItem.PurchaseType, orderItem.Amount);
                //}
            }

            return voucherUse;
        }

        public void DeleteVoucherDiscountUsed(VoucherDiscountUsedDeletion voucherDiscountUsedDeletion)
        {
            using (var dbTransaction = dal.Context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
            {
                foreach (var voucherUse in voucherDiscountUsedDeletion.VoucherUses)
                {
                    dal.Context.DeleteOrUpdate_VoucherUseCount(voucherUse.VoucherID);

                    dal.Context.DeleteOrUpdate_VoucherLoginUseCount(voucherUse.VoucherID,
                        voucherDiscountUsedDeletion.CompanyCode, voucherDiscountUsedDeletion.Username);

                    dal.Context.Delete_VoucherUseItem(null, voucherUse.UseID);

                    dal.Context.Delete_VoucherUse(voucherUse.UseID);
                }
                dbTransaction.Commit();
            }

        }
        
        public void InsertVoucherNotification(VoucherUserNotification voucherUserNotification)
        {
            var id = Guid.NewGuid();

            dal.Context.Insert_VoucherNotification(
                id, 
                voucherUserNotification.VoucherID,
                voucherUserNotification.CompanyCode,
                voucherUserNotification.Username,
                voucherUserNotification.ExternalCode,
                null,
                null,
                null,
                voucherUserNotification.UserEmail,
                DateTime.UtcNow, 
                UserContext.UserName
                );

            voucherUserNotification.ID = id;
        }

        public void UpdateVoucherNotification(Guid id, string notificationMessage, int? notificationStatusID, DateTime? notificationOnUtc)
        {
            var voucher = dal.Context.Update_VoucherNotification(
                id,
                notificationMessage,
                notificationStatusID,
                notificationOnUtc);

        }
    }
}