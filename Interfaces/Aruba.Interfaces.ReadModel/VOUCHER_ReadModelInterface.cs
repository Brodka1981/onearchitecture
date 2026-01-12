using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.Voucher;
using Aruba.Business.ReadModel.Voucher;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;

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
            //Mapping productCodes
            if (order.Items != null && order.Items.Any(i => !string.IsNullOrWhiteSpace(i.ProductCode)))
            {
                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
                foreach (var item in order.Items)
                {
                    if (string.IsNullOrWhiteSpace(item.ArticleCode) && !string.IsNullOrWhiteSpace(item.ProductCode))
                    {
                        var articleId = commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(item.ProductCode);
                        if (articleId.HasValue)
                        {
                            item.ArticleCode = articleId.Value.ToString();
                        }
                    }
                }
            }            

            var voucherDiscountResult = new VoucherDiscountResult();

            var voucher = dal.Context.Select_Voucher_By_Code(order.VoucherCode)
                .Where(p => !p.Deleted).SingleOrDefault();

            if (voucher == null)
            {
                voucherDiscountResult.DiscountFailedReason = Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotFound;
                return voucherDiscountResult;
            }

            if (voucher.VoucherCampaignID.HasValue)
            {
                var campaign = dal.Context.Select_VoucherCampaign(voucher.VoucherCampaignID.Value).SingleOrDefault();
                voucherDiscountResult.VoucherCampaign = campaign.Description;
                voucherDiscountResult.VoucherCampaignID = voucher.VoucherCampaignID.Value;
            }

            voucherDiscountResult.VoucherID = voucher.ID;
            voucherDiscountResult.VoucherVersion = voucher.Version;
            voucherDiscountResult.VoucherDescription = voucher.Description;
            voucherDiscountResult.VoucherExternalCode = voucher.ExternalCode;
            voucherDiscountResult.VoucherDiscountTypeID = voucher.DiscountTypeID;
            voucherDiscountResult.DiscountArticleCode = voucher.DiscountArticleCode;
            voucherDiscountResult.DiscountItems = new List<VoucherDiscountResult.VoucherDiscountItem>();

            ValidateVoucherRules(order, voucherDiscountResult, voucher);

            var discountableItems = voucherDiscountResult.DiscountItems.Where(p => p.DiscountItemFailedReason == null);

            if (discountableItems.Count() == 0)
            {
                return voucherDiscountResult;
            }

            //if(voucher.ApplyOnFirstDuplicateArticle)


            var totalDiscountableAmount = 0m;
            switch (voucher.DiscountTypeID)
            {
                case (int)VoucherDiscountType.Percentage:

                    foreach (var discountableItem in discountableItems)
                    {
                        var orderItem = order.Items.Single(p => p.Code == discountableItem.OrderItemCode);
                        discountableItem.DiscountAmount = Math.Round(orderItem.Amount * voucher.DiscountValue, 2, MidpointRounding.AwayFromZero);

                        totalDiscountableAmount += discountableItem.DiscountAmount;
                    }

                    break;

                case (int)VoucherDiscountType.Fixed:

                    var discountableOrderItems = order.Items.Where(p => discountableItems.Any(g => g.OrderItemCode == p.Code));

                    foreach (var orderItemGroupByVAT in discountableOrderItems.GroupBy(p => p.VAT))
                    {
                        var VAT = orderItemGroupByVAT.Key;
                        var amountGroupByVAT = orderItemGroupByVAT.Sum(p => p.Amount);

                        amountGroupByVAT *= (1 + VAT);
                        totalDiscountableAmount += Math.Round(amountGroupByVAT, 2, MidpointRounding.AwayFromZero);
                    }


                    break;

                case (int)VoucherDiscountType.Duration:

                    var discountableOrderItemsDuration = order.Items.Where(p => discountableItems.Any(g => g.OrderItemCode == p.Code) && (p.Duration.GetValueOrDefault(0) > 0));

                    foreach (var orderItem in discountableOrderItemsDuration)
                    {
                        var discountableItem = discountableItems.FirstOrDefault(di => di.OrderItemCode == orderItem.Code);
                        if (discountableItem != null)
                        {
                            discountableItem.DiscountAmount = Math.Round((orderItem.Amount / orderItem.Duration.Value) * Math.Min(Convert.ToInt32(voucher.DiscountValue), orderItem.Duration.Value), 2, MidpointRounding.AwayFromZero);
                            totalDiscountableAmount += discountableItem.DiscountAmount;
                        }                        
                    }

                    break;

                default:
                    throw new NotImplementedException("DiscountType not implemented:" +
                        ((VoucherDiscountType)voucher.DiscountTypeID).ToString());
            }

            var nominalDiscountAmount = 0m;
            switch (voucher.DiscountTypeID)
            {
                case (int)VoucherDiscountType.Percentage:
                case (int)VoucherDiscountType.Duration:
                    nominalDiscountAmount = totalDiscountableAmount;
                    break;
                case (int)VoucherDiscountType.Fixed:
                    nominalDiscountAmount = voucher.DiscountValue;
                    break;
                default:
                    throw new NotImplementedException("DiscountType not implemented:" +
                        ((VoucherDiscountType)voucher.DiscountTypeID).ToString());
            }

            if (voucher.ApplyOnlyOnFirstDiscountable)
                voucherDiscountResult.DiscountItems.Where(x => x.DiscountItemFailedReason == null).First().DiscountAmount = Math.Min(nominalDiscountAmount, totalDiscountableAmount);

            ValidateVoucherFilters(order, voucherDiscountResult, voucher);

            #region Future implementation
            /*
            if (voucher.MaxDiscountTypeID.HasValue)
            {
                var maxDiscountAmount = 0m;
                switch (voucher.MaxDiscountTypeID.Value)
                {
                    case (int)VoucherDiscountType.Percentage:
                        maxDiscountAmount = Math.Round(totalDiscountableAmount * voucher.MaxDiscountValue.Value, 2, MidpointRounding.AwayFromZero);
                        break;
                    case (int)VoucherDiscountType.Fixed:
                        maxDiscountAmount = voucher.MaxDiscountValue.Value;
                        break;
                    case (int)VoucherDiscountType.Duration:

                        var discountableOrderItemsDuration = order.Items.Where(p => discountableItems.Any(g => g.OrderItemCode == p.Code) && (p.Duration.GetValueOrDefault(0) > 0));
                        foreach (var orderItem in discountableOrderItemsDuration)
                        {
                            maxDiscountAmount += Math.Round((orderItem.Amount / orderItem.Duration.Value) * (Convert.ToInt32(voucher.MaxDiscountValue)), 2, MidpointRounding.AwayFromZero);
                        }                        
                        break;
                    default:
                        throw new NotImplementedException("MaxDiscountType not implemented:" +
                            ((VoucherDiscountType)voucher.MaxDiscountTypeID).ToString());
                }

                if (nominalDiscountAmount > maxDiscountAmount)
                {
                    if (!voucher.MaxDiscountThresholdActionID.HasValue ||
                        voucher.MaxDiscountThresholdActionID.Value == (int)VoucherDiscountThresholdAction.Fail)
                    {
                        voucherDiscountResult.DiscountFailedReason =
                            Business.ReadModel.Enums.VoucherDiscountFailedReason.MaxDiscountExceeded;

                        voucherDiscountResult.DiscountMessage = "MaxDiscount: " + maxDiscountAmount;
                        return voucherDiscountResult;

                    }
                    else if (voucher.MaxDiscountThresholdActionID.Value == (int)VoucherDiscountThresholdAction.Limit)
                    {
                        nominalDiscountAmount = maxDiscountAmount;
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
                        minDiscounted = Math.Round(totalDiscountableAmount * voucher.MinDiscountedValue.Value, 2, MidpointRounding.AwayFromZero);
                        break;
                    case (int)VoucherDiscountType.Fixed:
                        minDiscounted = voucher.MinDiscountedValue.Value;
                        break;
                    case (int)VoucherDiscountType.Duration:

                        var discountableOrderItemsDuration = order.Items.Where(p => discountableItems.Any(g => g.OrderItemCode == p.Code) && (p.Duration.GetValueOrDefault(0) > 0));
                        foreach (var orderItem in discountableOrderItemsDuration)
                        {
                            minDiscounted += Math.Round((orderItem.Amount / orderItem.Duration.Value) * (Convert.ToInt32(voucher.MinDiscountedValue)), 2, MidpointRounding.AwayFromZero);
                        }                        
                        break;
                    default:
                        throw new NotImplementedException("MinDiscountedType not implemented:" +
                            ((VoucherDiscountType)voucher.MinDiscountedTypeID).ToString());
                }

                if (minDiscounted <= totalDiscountableAmount)
                {
                    var maxDiscountAmount = (totalDiscountableAmount - minDiscounted);
                    if (nominalDiscountAmount > maxDiscountAmount)
                    {
                        if (!voucher.MinDiscountedThresholdActionID.HasValue ||
                            voucher.MinDiscountedThresholdActionID.Value == (int)VoucherDiscountThresholdAction.Fail)
                        {
                            voucherDiscountResult.DiscountFailedReason =
                                Business.ReadModel.Enums.VoucherDiscountFailedReason.MinDiscountedReached;

                            voucherDiscountResult.DiscountMessage = "MinDiscounted: " + minDiscounted;
                            return voucherDiscountResult;
                        }
                        else if (voucher.MinDiscountedThresholdActionID.Value == (int)VoucherDiscountThresholdAction.Limit)
                        {
                            nominalDiscountAmount = maxDiscountAmount;
                        }
                        else
                        {
                            throw new NotImplementedException("VoucherDiscountThresholdAction not implemented: " +
                                ((VoucherDiscountThresholdAction)voucher.MaxDiscountThresholdActionID).ToString());
                        }
                    }
                }
            }
            */
            #endregion

            /*  MaxNumberOfUsesReached */
            if (voucher.SameLoginMaxNumberOfUses != null)
            {
                var voucherLoginUse = dal.Context.Select_VoucherLoginUseCount(
                      voucher.ID, order.CompanyCode, order.Username)
                          .SingleOrDefault();

                if (voucherLoginUse != null &&
                    voucherLoginUse.CurrentNumberOfUses == voucher.SameLoginMaxNumberOfUses)
                {
                    voucherDiscountResult.DiscountFailedReason =
                        Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.MaxNumberOfUsesReached;

                    voucherDiscountResult.DiscountMessage =
                        "SameLoginMaxNumberOfUsesReached: " + voucher.SameLoginMaxNumberOfUses;

                    return voucherDiscountResult;
                }
            }

            var voucherCurrentNumberOfUses =
                dal.Context.Select_VoucherUseCount(voucher.ID)
                .Select(p => p.CurrentNumberOfUses)
                .SingleOrDefault();

            if (voucher.MaxNumberOfUses != null &&
                voucher.MaxNumberOfUses == voucherCurrentNumberOfUses)
            {
                voucherDiscountResult.DiscountFailedReason =
                    Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.MaxNumberOfUsesReached;

                voucherDiscountResult.DiscountMessage =
                    "MaxNumberOfUsesReached: " + voucher.MaxNumberOfUses;

                return voucherDiscountResult;
            }

            voucherDiscountResult.NominalDiscountAmount = nominalDiscountAmount;
            voucherDiscountResult.DiscountAmount = Math.Min(nominalDiscountAmount, totalDiscountableAmount);

            return voucherDiscountResult;
        }

        private void ValidateVoucherFilters(Order order, VoucherDiscountResult voucherDiscountResult, Managment.DAL.Contexts.Select_Voucher_By_Code_Result voucher)
        {
            var orderMinDuration = order
                .Items
                .Where(i => i.Duration > 0)
                .Min(i => i.Duration);

            var orderMaxDuration = order
                .Items
                .Max(i => i.Duration);

            var orderTotal = order.Items.Sum(i => i.Amount);

            //SOGLIA MINIMA
            if (voucher.MinFilterType.HasValue && voucher.MinFilterValue.HasValue)
            {
                switch (voucher.MinFilterType.Value)
                {
                    //TOTALE
                    case (int)VoucherDiscountFilterType.OrderTotal:
                        {
                            if (orderTotal < voucher.MinFilterValue.Value)
                            {
                                voucherDiscountResult.DiscountFailedReason =
                                    Business.ReadModel.Enums.VoucherDiscountFailedReason.MinOrderAmountNotReached;

                                voucherDiscountResult.DiscountMessage =
                                    string.Format("MinOrderAmountNotReached: Minimun amount :{0} - Order amount: {1}", voucher.MinFilterValue.Value, orderTotal);
                            }
                        }
                        break;
                    //DURATA
                    case (int)VoucherDiscountFilterType.OrderDuration:
                        {
                            if (orderMinDuration < voucher.MinFilterValue.Value)
                            {
                                voucherDiscountResult.DiscountFailedReason =
                                    Business.ReadModel.Enums.VoucherDiscountFailedReason.MinOrderDurationNotReached;

                                voucherDiscountResult.DiscountMessage =
                                    string.Format("MinOrderDurationNotReached: Minimun duration :{0} - Order duration: {1}", voucher.MinFilterValue.Value, orderMinDuration);
                            }
                        }
                        break;
                    default:
                        throw new NotImplementedException("VoucherDiscountFilterType not implemented:" +
                            ((VoucherDiscountFilterType)voucher.MinFilterType.Value).ToString());
                }
            }

            //SOGLIA MASSIMA
            if (voucher.MaxFilterType.HasValue && voucher.MaxFilterValue.HasValue)
            {
                switch (voucher.MaxFilterType.Value)
                {
                    //TOTALE
                    case (int)VoucherDiscountFilterType.OrderTotal:
                        {
                            if (orderTotal > voucher.MaxFilterValue.Value)
                            {
                                voucherDiscountResult.DiscountFailedReason =
                                    Business.ReadModel.Enums.VoucherDiscountFailedReason.MaxOrderAmountExceeded;

                                voucherDiscountResult.DiscountMessage =
                                    string.Format("MaxOrderAmountExceeded: Maximum amount :{0} - Order amount: {1}", voucher.MaxFilterValue.Value, orderTotal);
                            }
                        }
                        break;
                    //DURATA
                    case (int)VoucherDiscountFilterType.OrderDuration:
                        {
                            if (orderMaxDuration > voucher.MaxFilterValue.Value) 
                            {
                                voucherDiscountResult.DiscountFailedReason =
                                    Business.ReadModel.Enums.VoucherDiscountFailedReason.MaxOrderDurationExceeded;

                                voucherDiscountResult.DiscountMessage =
                                    string.Format("MaxOrderDurationExceeded: Maximum duration :{0} - Order duration: {1}", voucher.MaxFilterValue.Value, orderMaxDuration);
                            }
                        }
                        break;
                    default:
                        throw new NotImplementedException("VoucherDiscountFilterType not implemented:" +
                            ((VoucherDiscountFilterType)voucher.MaxFilterType.Value).ToString());
                }
            }

        }


        private void ValidateVoucherRules(Order order, VoucherDiscountResult voucherDiscountResult, Managment.DAL.Contexts.Select_Voucher_By_Code_Result voucher)
        {
            /* ValidityRangeRule */

            var select_VoucherValidityRangeRule_Result_List =
                dal.Context.Select_VoucherValidityRangeRule(voucher.ID).ToList();

            if ((voucher.AllowOnlyValidRangeRules && !select_VoucherValidityRangeRule_Result_List.Any(
                    vrr => vrr.Allow && (vrr.ValidityBeginUtc <= DateTime.UtcNow && vrr.ValidityEndUtc >= DateTime.UtcNow))) ||

               (!voucher.AllowOnlyValidRangeRules && select_VoucherValidityRangeRule_Result_List.Any(
                vrr => !vrr.Allow && (vrr.ValidityBeginUtc <= DateTime.UtcNow && vrr.ValidityEndUtc >= DateTime.UtcNow))))
            {
                voucherDiscountResult.DiscountFailedReason = Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed;
                voucherDiscountResult.DiscountMessage = "ValidityRange";
                return;
            }

            /* CompanyRule */

            var select_VoucherCompanyRule_Result_List = dal.Context.Select_VoucherCompanyRule(voucher.ID).ToList();

            if ((voucher.AllowOnlyCompanyRules && !select_VoucherCompanyRule_Result_List.Any(
                    cr => cr.Allow && cr.CompanyCode.Equals(order.CompanyCode, StringComparison.InvariantCultureIgnoreCase))) ||

                 (!voucher.AllowOnlyCompanyRules && select_VoucherCompanyRule_Result_List.Any(
                    cr => !cr.Allow && cr.CompanyCode.Equals(order.CompanyCode, StringComparison.InvariantCultureIgnoreCase))))
            {
                voucherDiscountResult.DiscountFailedReason =
                    Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed;

                voucherDiscountResult.DiscountMessage = "Company";
                return;
            }

            /* LoginRule */
            //var select_VoucherLoginRuleLst = dal.Context.Select_VoucherLoginRule(voucher.ID).ToList();
            //if (select_VoucherLoginRuleLst.Any())
            //{
            //    var disabledLogins = select_VoucherLoginRuleLst.Where(p => !p.Allow);
            //    if (disabledLogins.Any())
            //    {
            //        if (string.IsNullOrEmpty(order.Username))
            //        {
            //            // rule defined, username required
            //        }
            //        else
            //        {
            //            if (select_VoucherLoginRuleLst.Any(p => p.Username == order.Username && p.CompanyCode == order.CompanyCode))
            //            {
            //                // listed in disabled logins
            //            }
            //        }
            //    }

            //    var allowedLogins = select_VoucherLoginRuleLst.Where(p => p.Allow);
            //    if (allowedLogins.Any())
            //    {
            //        if (string.IsNullOrEmpty(order.Username))
            //        {
            //            // rule defined, username required
            //        }
            //        else
            //        {
            //            if (!select_VoucherLoginRuleLst.Any(p => p.Username == order.Username && p.CompanyCode == order.CompanyCode))
            //            {
            //                // not listed in allowed logins
            //            }
            //        }
            //    }
            //}

            if (!string.IsNullOrEmpty(order.Username))
            {
                var select_VoucherLoginRule_Result_List = dal.Context.Select_VoucherLoginRule(voucher.ID).ToList();

                if ((voucher.AllowOnlyLoginRules && !select_VoucherLoginRule_Result_List.Any(
                        lr => lr.Allow && lr.Username == order.Username && lr.CompanyCode.Equals(order.CompanyCode, StringComparison.InvariantCultureIgnoreCase))) ||

                    (!voucher.AllowOnlyLoginRules && select_VoucherLoginRule_Result_List.Any(
                        lr => !lr.Allow && lr.Username == order.Username && lr.CompanyCode.Equals(order.CompanyCode, StringComparison.InvariantCultureIgnoreCase))))
                {
                    voucherDiscountResult.DiscountFailedReason =
                        Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed;

                    voucherDiscountResult.DiscountMessage = "Login";
                    return;
                }
            }
            else if (voucher.AllowOnlyLoginRules)
            {
                voucherDiscountResult.DiscountFailedReason =
                    Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed;

                voucherDiscountResult.DiscountMessage = "Login";
                return;
            }

            /* SalesAreaRule */

            var select_VoucherSalesAreaRule_Result_List = dal.Context.Select_VoucherSalesAreaRule(voucher.ID).ToList();

            if ((voucher.AllowOnlySalesAreaRules && !select_VoucherSalesAreaRule_Result_List.Any(
                    sar => sar.Allow && sar.SalesAreaCode == order.SalesAreaCode && sar.CompanyCode.Equals(order.CompanyCode, StringComparison.InvariantCultureIgnoreCase))) ||

                (!voucher.AllowOnlySalesAreaRules && select_VoucherSalesAreaRule_Result_List.Any(
                    sar => !sar.Allow && sar.SalesAreaCode == order.SalesAreaCode && sar.CompanyCode.Equals(order.CompanyCode, StringComparison.InvariantCultureIgnoreCase))))
            {
                voucherDiscountResult.DiscountFailedReason =
                    Aruba.Business.ReadModel.Enums.VoucherDiscountFailedReason.NotAllowed;

                voucherDiscountResult.DiscountMessage = "SalesArea";
                return;
            }

            var select_VoucherProductFamilyRule_Result_List = dal.Context.Select_VoucherProductFamilyRule(voucher.ID).ToList();
            var select_VoucherArticleRule_Result_List = dal.Context.Select_VoucherArticleRule(voucher.ID).ToList();
            var select_VoucherPurchaseTypeRule_Result_List = dal.Context.Select_VoucherPurchaseTypeRule(voucher.ID).ToList();
            var select_VoucherMetadataRule_Result_List = dal.Context.Select_VoucherMetadataRule(voucher.ID).ToList();
            /**/
            var select_VoucherArticleNotAllowed_Result_List = dal.Context.Select_VoucherArticleNotAllowed(voucher.ID).ToList();

            foreach (var orderItem in order.Items)
            {
                var orderDiscountItem = new VoucherDiscountResult.VoucherDiscountItem
                {
                    OrderItemCode = orderItem.Code
                };

                /* ProductTypeRule */
                if ((voucher.AllowOnlyProductFamilyRules && !select_VoucherProductFamilyRule_Result_List.Any(
                        pfr => pfr.Allow && pfr.ProductFamilyCode == orderItem.ProductFamilyCode && pfr.CompanyCode.Equals(order.CompanyCode, StringComparison.InvariantCultureIgnoreCase))) ||

                    (!voucher.AllowOnlyProductFamilyRules && select_VoucherProductFamilyRule_Result_List.Any(
                        pfr => !pfr.Allow && pfr.ProductFamilyCode == orderItem.ProductFamilyCode && pfr.CompanyCode.Equals(order.CompanyCode, StringComparison.InvariantCultureIgnoreCase))))
                {
                    orderDiscountItem.DiscountItemFailedReason =
                        Aruba.Business.ReadModel.Enums.VoucherDiscountItemFailedReason.NotAllowed;

                    orderDiscountItem.DiscountMessage = "ProductFamily";
                }

                if (orderDiscountItem.DiscountItemFailedReason == null)
                {
                    /* ArticleRule */
                    if ((voucher.AllowOnlyArticleRules && !select_VoucherArticleRule_Result_List.Any(
                            ar => ar.Allow && ar.ArticleCode == orderItem.ArticleCode && ar.CompanyCode.Equals(order.CompanyCode, StringComparison.InvariantCultureIgnoreCase))) ||

                        (!voucher.AllowOnlyArticleRules && select_VoucherArticleRule_Result_List.Any(
                            ar => !ar.Allow && ar.ArticleCode == orderItem.ArticleCode && ar.CompanyCode.Equals(order.CompanyCode, StringComparison.InvariantCultureIgnoreCase))))
                    {
                        orderDiscountItem.DiscountItemFailedReason =
                            Aruba.Business.ReadModel.Enums.VoucherDiscountItemFailedReason.NotAllowed;

                        orderDiscountItem.DiscountMessage = "Article";
                    }
                }

                if (orderDiscountItem.DiscountItemFailedReason == null)
                {
                    /* ArticleNotAllowedRule */
                    if ((select_VoucherArticleNotAllowed_Result_List.Any(
                            ar => ar.Allow && ar.ArticleCode == orderItem.ArticleCode && ar.CompanyCode.Equals(order.CompanyCode, StringComparison.InvariantCultureIgnoreCase))))
                    {
                        orderDiscountItem.DiscountItemFailedReason =
                            Aruba.Business.ReadModel.Enums.VoucherDiscountItemFailedReason.NotAllowed;

                        orderDiscountItem.DiscountMessage = "ArticleNotAllowed";
                    }
                }


                if (orderDiscountItem.DiscountItemFailedReason == null)
                {
                    /* PurchaseTypeRule */
                    if ((voucher.AllowOnlyPurchaseTypeRules && !select_VoucherPurchaseTypeRule_Result_List.Any(
                            ptr => ptr.Allow && ptr.PurchaseTypeCode == orderItem.PurchaseTypeCode)) ||

                       (!voucher.AllowOnlyPurchaseTypeRules && select_VoucherPurchaseTypeRule_Result_List.Any(
                            ptr => !ptr.Allow && ptr.PurchaseTypeCode == orderItem.PurchaseTypeCode)))
                    {
                        orderDiscountItem.DiscountItemFailedReason =
                            Aruba.Business.ReadModel.Enums.VoucherDiscountItemFailedReason.NotAllowed;

                        orderDiscountItem.DiscountMessage = "PurchaseType";
                    }
                }

                if (orderDiscountItem.DiscountItemFailedReason == null)
                {
                    /* Tutti i metadati abilitati del voucher devono essere presenti in input nell'ordine */

                    var metadata = select_VoucherMetadataRule_Result_List
                                     .Where(x => x.Allow == true)
                                     .Select(x => x.MetadataCode);
                    /* MOD. 20/10/2016 Almeno un metadato di quelli configuerati nel voucher deve essere presente */
                    var MetadataMatch = orderItem.MetadataItems == null ? false : metadata
                                         .Intersect(orderItem.MetadataItems.Select(x => x.Item), StringComparer.OrdinalIgnoreCase)
                                         .Count() > 0;

                    /* MetadataRule */
                    if ((voucher.AllowOnlyMetadataRules && !MetadataMatch) ||
                        (!voucher.AllowOnlyMetadataRules && (select_VoucherMetadataRule_Result_List.Any(
                                                                        ptr => !ptr.Allow &&
                                                                        (orderItem.MetadataItems != null && orderItem.MetadataItems.Any(mdi => mdi.Item == ptr.MetadataCode))
                                                                    )
                                                            )
                       )
                    )

                    //ptr.MetadataCode == orderItem.MetadataItems.FirstOrDefault(x => x.Item == ptr.MetadataCode).Item))))
                    {
                        orderDiscountItem.DiscountItemFailedReason =
                            Aruba.Business.ReadModel.Enums.VoucherDiscountItemFailedReason.NotAllowed;

                        orderDiscountItem.DiscountMessage = "Metadata";
                    }
                }


                if (orderDiscountItem.DiscountItemFailedReason == null)
                {
                    /* IsPromotionalArticle */
                    if (!voucher.AllowPromotionalArticles && orderItem.IsPromotionalArticle)
                    {
                        orderDiscountItem.DiscountItemFailedReason =
                               Aruba.Business.ReadModel.Enums.VoucherDiscountItemFailedReason.NotAllowed;

                        orderDiscountItem.DiscountMessage = "PromotionalArticle";
                    }
                }

                voucherDiscountResult.DiscountItems.Add(orderDiscountItem);
            }

            if (voucher.ApplyOnlyOnFirstDiscountable)
            {
                var discountableItems = voucherDiscountResult.DiscountItems.Where(p => p.DiscountItemFailedReason == null);
                if (discountableItems.Count() > 0)
                {
                    var candidate = discountableItems
                        .Where(x => order.Items.Any(y =>
                            y.Code == x.OrderItemCode &&
                            ((y.Amount * (1 + y.VAT)) >= voucher.DiscountValue) &&
                            x.DiscountItemFailedReason == null)).FirstOrDefault();
                    if (candidate != null)
                    {
                        discountableItems.ToList().Where(x => x.OrderItemCode != candidate.OrderItemCode).ToList().ForEach(
                            x =>
                            {
                                x.DiscountItemFailedReason = Aruba.Business.ReadModel.Enums.VoucherDiscountItemFailedReason.NotAllowed;
                                x.DiscountMessage = "VoucherNotApplicable";
                            }
                            );
                    }
                    else
                    {
                        var invalidAmountItems = discountableItems
                        .Where(x => order.Items.Any(y =>
                            y.Code == x.OrderItemCode &&
                            ((y.Amount * (1 + y.VAT)) < voucher.DiscountValue) &&
                            x.DiscountItemFailedReason == null));
                        if (invalidAmountItems != null)
                        {
                            discountableItems.ToList().Where(x => x.DiscountItemFailedReason == null).ToList().ForEach(
                            x =>
                            {
                                x.DiscountItemFailedReason = Aruba.Business.ReadModel.Enums.VoucherDiscountItemFailedReason.NotAllowed;
                                x.DiscountMessage = "AmountNotApplicable";
                            }
                            );
                        }
                    }
                }
            }


        }


        public GetVouchersResult GetVouchers(string code, string description, string externalCode, int? voucherCampaignID, int? discountTypeID, string salesAreaCode, string productFamilyCode, string companyCode, bool? deleted, DateTime? createdFromUtc, DateTime? createdToUtc, string username, int currentPage, int pageSize)
        {
            GetVouchersResult result = new GetVouchersResult();

            var totRec = new ObjectParameter("TotRec", typeof(int));
            result.Vouchers = dal.Context.Search_Vouchers_Paged(code, description, externalCode, voucherCampaignID, discountTypeID, companyCode, deleted,
                    createdFromUtc, createdToUtc, salesAreaCode, productFamilyCode, username, currentPage, pageSize, totRec)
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

        public GetVoucherUsesResult GetVouchersUses(int? voucherID, string voucherCode, string description, string externalCode, int? voucherCampaignID, int? discountTypeID, string companyCode, string productFamilyCode, string articleCode, string purchaseTypeCode, DateTime? usedFromUtc, DateTime? usedToUtc, string username, string salesAreaCode, string orderCode, int currentPage, int pageSize, string metadataCode)
        {
            GetVoucherUsesResult result = new GetVoucherUsesResult();

            var totRec = new ObjectParameter("TotRec", typeof(int));
            result.Vouchers = dal.Context.Search_VoucherUses_Paged(voucherID, voucherCode, description, externalCode, voucherCampaignID, discountTypeID, companyCode,
                    productFamilyCode, articleCode, purchaseTypeCode, usedFromUtc, usedToUtc, username, salesAreaCode, orderCode, currentPage, pageSize, totRec, metadataCode)
                .Select(x => new VoucherUsesResult()
                {
                    UseID = x.ID,
                    VoucherID = x.VoucherID,
                    VoucherCode = x.VoucherCode,
                    CompanyCode = x.CompanyCode,
                    OrderCode = x.OrderCode,
                    UsedOnUtc = x.UsedOnUtc,
                    Username = x.Username,
                    DiscountAmount = x.DiscountAmount,
                    SalesAreaCode = x.SalesAreaCode
                })
                .ToList();

            result.Count = (int)totRec.Value;
            return result;
        }

        public List<VoucherUseResult> GetVoucherUsesByOrderCode(string orderCode)
        {
            return dal
                .Context
                .Select_VoucherUse_By_OrderCode(orderCode)
                .Select(vu => new VoucherUseResult()
                {
                    CompanyCode = vu.CompanyCode,
                    DiscountAmount = vu.DiscountAmount,
                    OrderCode = vu.OrderCode,
                    SalesAreaCode = vu.SalesAreaCode,
                    UsedOnUtc = vu.UsedOnUtc,
                    ID = vu.ID,
                    Username = vu.Username,
                    VoucherID = vu.VoucherID,
                    VoucherVersion = vu.VoucherVersion,
                })
                .ToList();
        }

        public GetVoucherHistoryResult GetVoucherHistory(int voucherID)
        {
            GetVoucherHistoryResult result = new GetVoucherHistoryResult();

            var voucher = dal.Context.Select_Voucher_By_ID(voucherID).SingleOrDefault();
            if (voucher != null)
            {
                result.VoucherHistory = new List<VoucherHistoryResult>();

                result.VoucherHistory.Add(new VoucherHistoryResult()
                {
                    VoucherVersion = voucher.Version,
                    VoucherHistoryActionID = (int)VoucherHistoryAction.Added,
                    HistorizedBy = voucher.CreatedBy,
                    HistorizedOnUtc = voucher.CreatedOnUtc,
                });

                var voucherHistory = dal.Context.Select_VoucherHistory(voucherID)
                    .Select(p => new VoucherHistoryResult()
                    {
                        VoucherVersion = p.VoucherVersion,
                        VoucherHistoryActionID = (int)VoucherHistoryAction.Updated,
                        HistorizedBy = p.HistorizedBy,
                        HistorizedOnUtc = p.HistorizedOnUtc,
                        VoucherJSON = p.VoucherJSON
                    })
                    .ToList();

                result.VoucherHistory.AddRange(voucherHistory);

                if (voucher.Deleted)
                {
                    result.VoucherHistory.Add(new VoucherHistoryResult()
                    {
                        VoucherVersion = voucher.Version,
                        VoucherHistoryActionID = (int)VoucherHistoryAction.Deleted,
                        HistorizedBy = voucher.DeletedBy,
                        HistorizedOnUtc = voucher.DeletedOnUtc.Value,
                    });
                }

                result.VoucherID = voucher.ID;
                // result.Count = result.VoucherHistory.Count;
            }

            return result;
        }

        public GetVoucherUseItemsResult GetVoucherUseItems(string useID)
        {
            GetVoucherUseItemsResult result = new GetVoucherUseItemsResult();

            result.VoucherUseItems = dal.Context.Select_VoucherUseItems(useID)
                .Select(x => new VoucherUseItemsResult()
                {
                    Amount = x.Amount,
                    UseID = x.UseID,
                    Code = x.OrderItemCode,
                    ArticleCode = x.ArticleCode,
                    ProductFamilyCode = x.ProductFamilyCode,
                    PurchaseTypeCode = x.PurchaseTypeCode,
                    IsPromotionalArticle = x.IsPromotionalArticle,
                    ID = x.ID,
                    IVA = x.IVA,
                    DiscountAmount = x.DiscountAmount,
                    Applied = x.Applied
                })
                .ToList();

            result.Count = result.VoucherUseItems.Count;
            return result;
        }

        public GetVoucherUsesByItemCodeResult GetVoucherUsesByItemCode(string companyCode, string orderCode, string orderItemCode)
        {
            GetVoucherUsesByItemCodeResult result = new GetVoucherUsesByItemCodeResult();

            var voucherUses = dal.Context.Select_VoucherUsesByItemCode(companyCode, orderCode, orderItemCode);

            result.VoucherUseItems = voucherUses.Select(p => new VoucherUsesByItemResult()
            {
                VoucherID = p.VoucherID,
                VoucherVersion = p.VoucherVersion,
                VoucherCode = p.Code,
                DiscountTypeID = p.DiscountTypeID,
                DiscountValue = p.DiscountValue,
                CompanyCode = p.CompanyCode,
                Username = p.Username,
                SalesAreaCode = p.SalesAreaCode,
                OrderCode = p.OrderCode,
                UsedOnUtc = p.UsedOnUtc,
                UseID = p.UseID,
                ArticleCode = p.ArticleCode,
                ProductFamilyCode = p.ProductFamilyCode,
                PurchaseTypeCode = p.PurchaseTypeCode,
                IsPromotionalArticle = p.IsPromotionalArticle,
                Amount = p.Amount,
                IVA = p.IVA,
                DiscountAmount = p.DiscountAmount,
                Applied = p.Applied,
                OrderItemCode = p.OrderItemCode,
            })
                .ToList();


            result.Count = result.VoucherUseItems.Count;
            return result;
        }

        public GetVouchersWithPagingResult GetArubaVouchers(int idAnagrafica, bool calcCount, int pageNumber = 1, int itemsOnPage = 10, bool onlyActive = true, int? idVoucherType = null, int? idCurrency = null)
        {
            var count = 0;
            if (calcCount)
            {
                var timeout = dal.Context.Database.CommandTimeout; // store current timeout
                dal.Context.Database.CommandTimeout = 180; // set timeout 3 minutes
                var countParam = new ObjectParameter("vouchersCount", typeof(int));
                dal.Context.USP_GetVouchersCountByAnagrafica(idAnagrafica, idCurrency, idVoucherType, onlyActive, countParam);
                count = Convert.ToInt32(countParam.Value);
                dal.Context.Database.CommandTimeout = timeout;
            }
            var result = new GetVouchersWithPagingResult
            {
                VouchersCount = count,
                Vouchers = dal.Context.USP_GetVouchersByAnagrafica(idAnagrafica, idCurrency, idVoucherType, onlyActive, itemsOnPage, pageNumber)
                .Select(v => new GetVoucherWithPagingResult()
                {
                    VoucherKey = v.VoucherKey,
                    Description = v.Description,
                    Url = v.Url,
                    VoucherType = v.VoucherType,
                    Currency = v.Currency,
                    Price = v.Price,
                    DiscountTypeID = v.DiscountTypeID,
                    SentDate = v.SentDate,
                    DutyDuration = v.DutyDuration,
                    VoucherStatusID = v.VoucherStatusID,
                    ExpirationDate = v.ExpirationDate
                }).ToList()
            };
            return result;
        }

        public GetVoucherResult GetActiveVoucher(string code)
        {
            var voucher = dal.Context.Select_Voucher_By_Code(code)
                .Where(p => !p.Deleted)
                .Select(x => new GetVoucherResult()
                {
                    ID = x.ID,
                    Code = x.Code,
                    Description = x.Description,
                    ExternalCode = x.ExternalCode,
                    VoucherCampaignID = x.VoucherCampaignID,
                    AllowOnlyArticleRules = x.AllowOnlyArticleRules,
                    AllowOnlyCompanyRules = x.AllowOnlyCompanyRules,
                    AllowOnlyLoginRules = x.AllowOnlyLoginRules,
                    AllowOnlyProductFamilyRules = x.AllowOnlyProductFamilyRules,
                    AllowOnlyPurchaseTypeRules = x.AllowOnlyPurchaseTypeRules,
                    AllowPromotionalArticles = x.AllowPromotionalArticles,
                    AllowOnlySalesAreaRules = x.AllowOnlySalesAreaRules,
                    AllowOnlyValidRangeRules = x.AllowOnlyValidRangeRules,
                    CreatedBy = x.CreatedBy,
                    CreatedOnUtc = x.CreatedOnUtc,
                    Deleted = x.Deleted,
                    DeletedBy = x.DeletedBy,
                    DeletedOnUtc = x.DeletedOnUtc,
                    DiscountArticleCode = x.DiscountArticleCode,
                    DiscountTypeID = x.DiscountTypeID,
                    DiscountValue = x.DiscountValue,
                    //MaxDiscountThresholdActionID = x.MaxDiscountThresholdActionID,
                    //MaxDiscountTypeID = x.MaxDiscountTypeID,
                    //MaxDiscountValue = x.MaxDiscountValue,
                    MaxNumberOfUses = x.MaxNumberOfUses,
                    //MinDiscountedThresholdActionID = x.MinDiscountedThresholdActionID,
                    //MinDiscountedTypeID = x.MinDiscountedTypeID,
                    //MinDiscountedValue = x.MinDiscountedValue,
                    ModifiedBy = x.ModifiedBy,
                    ModifiedOnUtc = x.ModifiedOnUtc,
                    SameLoginMaxNumberOfUses = x.SameLoginMaxNumberOfUses,
                    Version = x.Version
                })
                .SingleOrDefault();

            FillVoucherResult(voucher);

            return voucher;
        }

        #region TEMPLATES
        public GetTemplatesResult GetTemplates(string companyCode)
        {
            //TODO: VoucherTemplates - check USP
            GetTemplatesResult result = new GetTemplatesResult();

            result.Templates = dal.Context.USP_Select_VoucherTemplates(companyCode)
                .Select(x => new Aruba.Business.ReadModel.Voucher.Template()
                {
                    Description = x.Description,
                    ID = x.ID,
                    ValidityBeginUtc = x.ValidityBeginUtc,
                    ValidityEndUtc = x.ValidityEndUtc,
                    VoucherID = x.VoucherID
                })
                .ToList();

            return result;
        }

        public Template GetTemplate(string companyCode, int templateID)
        {
            //TODO: VoucherTemplates - check USP
            Template result = new Template();

            result = dal.Context.USP_Select_Template(templateID, companyCode)
                .Select(x => new Aruba.Business.ReadModel.Voucher.Template()
                {
                    Description = x.Description,
                    ID = x.ID,
                    ValidityBeginUtc = x.ValidityBeginUtc,
                    ValidityEndUtc = x.ValidityEndUtc,
                    VoucherID = x.VoucherID,
                    Deleted = x.Deleted,
                    DeletedBy = x.DeletedBy,
                    DeletedOnUtc = x.DeletedOnUtc
                })
                .FirstOrDefault();

            result.TemplateProductFamilyRules = dal.Context.USP_Select_TemplateProductFamilyRule(templateID).Select(x => new Aruba.Business.ReadModel.Voucher.TemplateProductFamilyRule()
            {
                Allow = x.Allow,
                ProductFamilyCode = x.ProductFamilyCode,
            }).ToList();

            return result;
        }

        #endregion TEMPLATES

        public GetVoucherCampaignsResult GetVoucherCampaigns(string companyCode)
        {

            GetVoucherCampaignsResult result = new GetVoucherCampaignsResult();

            result.Campaigns = dal.Context.Select_VoucherCampaigns(companyCode)
                .Select(x => new Aruba.Business.ReadModel.Voucher.Campaign()
                {
                    Description = x.Description,
                    ID = x.ID,
                    ExternalCode = x.ExternalCode
                })
                .ToList();

            return result;
        }

        public Business.ReadModel.Voucher.Campaign GetVoucherCampaign(int campaignId)
        {
            return dal.Context.Select_VoucherCampaign(campaignId).Select(campaign => new Business.ReadModel.Voucher.Campaign
            {
                ID = campaign.ID,
                Description = campaign.Description,
                ExternalCode = campaign.ExternalCode
            }).FirstOrDefault();
        }

        public GetVoucherResult GetVoucher(int id)
        {
            var voucher = dal.Context.Select_Voucher_By_ID(id)
                .Select(x => new GetVoucherResult()
                {
                    ID = x.ID,
                    Code = x.Code,
                    Description = x.Description,
                    ExternalCode = x.ExternalCode,
                    VoucherCampaignID = x.VoucherCampaignID,
                    AllowOnlyArticleRules = x.AllowOnlyArticleRules,
                    AllowOnlyCompanyRules = x.AllowOnlyCompanyRules,
                    AllowOnlyLoginRules = x.AllowOnlyLoginRules,
                    AllowOnlyProductFamilyRules = x.AllowOnlyProductFamilyRules,
                    AllowOnlyPurchaseTypeRules = x.AllowOnlyPurchaseTypeRules,
                    AllowPromotionalArticles = x.AllowPromotionalArticles,
                    AllowOnlySalesAreaRules = x.AllowOnlySalesAreaRules,
                    AllowOnlyMetadataRules = x.AllowOnlyMetadataRules,
                    AllowOnlyValidRangeRules = x.AllowOnlyValidRangeRules,
                    ApplyOnlyOnFirstDiscountable = x.ApplyOnlyOnFirstDiscountable,
                    CreatedBy = x.CreatedBy,
                    CreatedOnUtc = x.CreatedOnUtc,
                    Deleted = x.Deleted,
                    DeletedBy = x.DeletedBy,
                    DeletedOnUtc = x.DeletedOnUtc,
                    DiscountArticleCode = x.DiscountArticleCode,
                    DiscountTypeID = x.DiscountTypeID,
                    DiscountValue = x.DiscountValue,
                    MinDiscountedValue = x.MinDiscountedValue,
                    MinDiscountedTypeID = x.MinDiscountedTypeID,
                    MinDiscountedThresholdActionID = x.MinDiscountedThresholdActionID,
                    MaxDiscountValue = x.MaxDiscountValue,
                    MaxDiscountTypeID = x.MaxDiscountTypeID,
                    MaxDiscountThresholdActionID = x.MaxDiscountThresholdActionID,
                    MaxNumberOfUses = x.MaxNumberOfUses,
                    ModifiedBy = x.ModifiedBy,
                    ModifiedOnUtc = x.ModifiedOnUtc,
                    SameLoginMaxNumberOfUses = x.SameLoginMaxNumberOfUses,
                    Version = x.Version,
                    MinFilterType = x.MinFilterType,
                    MinFilterValue = x.MinFilterValue,
                    MaxFilterType = x.MaxFilterType,
                    MaxFilterValue = x.MaxFilterValue,
                })
                .SingleOrDefault();

            FillVoucherResult(voucher);

            return voucher;
        }

        private void FillVoucherResult(GetVoucherResult voucher)
        {
            if (voucher != null)
            {
                voucher.SalesAreaRules = dal.Context.Select_VoucherSalesAreaRule(voucher.ID).Select(x => new SaleAreaRule()
                {
                    Allow = x.Allow,
                    CompanyCode = x.CompanyCode,
                    SalesAreaCode = x.SalesAreaCode
                }).ToList();

                voucher.ProductFamilyRules = dal.Context.Select_VoucherProductFamilyRule(voucher.ID).Select(x => new ProductFamilyRule()
                {
                    Allow = x.Allow,
                    CompanyCode = x.CompanyCode,
                    ProductFamilyCode = x.ProductFamilyCode,
                }).ToList();

                voucher.ArticleRules = dal.Context.Select_VoucherArticleRule(voucher.ID).Select(x => new ArticleRule()
                {
                    Allow = x.Allow,
                    CompanyCode = x.CompanyCode,
                    ArticleCode = x.ArticleCode,
                }).ToList();

                voucher.PurchaseTypeRules = dal.Context.Select_VoucherPurchaseTypeRule(voucher.ID).Select(x => new PurchaseTypeRule()
                {
                    Allow = x.Allow,
                    PurchaseTypeCode = x.PurchaseTypeCode,
                }).ToList();

                voucher.MetadataRules = dal.Context.Select_VoucherMetadataRule(voucher.ID).Select(x => new MetadataRules()
                {
                    Allow = x.Allow,
                    CompanyCode = x.CompanyCode,
                    MetadataCode = x.MetadataCode,
                }).ToList();

                voucher.ArticlesNotAllowed = dal.Context.Select_VoucherArticleNotAllowed(voucher.ID).Select(x => new ArticleNotAllowed()
                {
                    Allow = x.Allow,
                    CompanyCode = x.CompanyCode,
                    ArticleCode = x.ArticleCode,
                }).ToList();



                voucher.ValidityRangeRules = dal.Context.Select_VoucherValidityRangeRule(voucher.ID).Select(x => new ValidityRangeRule()
                {
                    Allow = x.Allow,
                    ValidityBeginUtc = x.ValidityBeginUtc,
                    ValidityEndUtc = x.ValidityEndUtc
                }).ToList();

                voucher.CurrentNumberOfUses = dal.Context.Select_VoucherUseCount(voucher.ID).Select(p => p.CurrentNumberOfUses).SingleOrDefault();
            }
        }

        public GetVoucherUsesCountResult GetVoucherUsesCount(DateTime? usedFromUtc, DateTime? usedToUtc, VoucherPeriodCount? periodCount, int? voucherCampaignID)
        {
            var getVoucherUsesCountResult = new GetVoucherUsesCountResult();
            getVoucherUsesCountResult.UsesCounts = new List<GetVoucherUsesCountResult.UsesCount>();

            foreach (var periodCountInterval in GetPeriodCountIntervals(usedFromUtc, usedToUtc, periodCount)
                        .Select(pci => new Tuple<DateTime?, DateTime?>(pci.Item1, pci.Item2)))
            {
                var count = dal.Context.Count_VoucherUses(
                    periodCountInterval.Item1, periodCountInterval.Item2, voucherCampaignID).Single().Value;

                getVoucherUsesCountResult.UsesCounts.Add(new GetVoucherUsesCountResult.UsesCount
                {
                    FirstDateOfPeriod = periodCountInterval.Item1,
                    Count = count,
                });
            }

            return getVoucherUsesCountResult;
        }

        public GetVoucherUseItemsGroupByArticleCountResult GetVoucherUseItemsGroupByArticleCount(DateTime? usedFromUtc, DateTime? usedToUtc, VoucherPeriodCount? periodCount, int? voucherCampaignID)
        {
            var getVoucherUseItemsGroupByArticleCountResult =
                new GetVoucherUseItemsGroupByArticleCountResult();

            getVoucherUseItemsGroupByArticleCountResult.UseItemsGroupByArticleCounts =
                new List<GetVoucherUseItemsGroupByArticleCountResult.UseItemsGroupByArticleCount>();

            foreach (var periodCountInterval in GetPeriodCountIntervals(usedFromUtc, usedToUtc, periodCount)
                                                    .Select(pci => new Tuple<DateTime?, DateTime?>(pci.Item1, pci.Item2)))
            {
                var articleUsesCounts = dal.Context.Count_VoucherUseItems_GroupBy_Article(
                    periodCountInterval.Item1, periodCountInterval.Item2, voucherCampaignID)
                        .Select(vui => new GetVoucherUseItemsGroupByArticleCountResult.UseItemsGroupByArticleCount.ArticleUsesCount
                        {
                            ArticleCode = vui.ArticleCode,
                            Count = vui.Count.Value,
                        })
                        .ToList();

                getVoucherUseItemsGroupByArticleCountResult.UseItemsGroupByArticleCounts.Add(new GetVoucherUseItemsGroupByArticleCountResult.UseItemsGroupByArticleCount
                {
                    FirstDateOfPeriod = periodCountInterval.Item1,
                    ArticleUsesCounts = articleUsesCounts,
                });
            }

            return getVoucherUseItemsGroupByArticleCountResult;
        }

        private List<Tuple<DateTime?, DateTime?>> GetPeriodCountIntervals(DateTime? fromUtc, DateTime? toUtc, VoucherPeriodCount? periodCount)
        {
            var periodCountIntervals = new List<Tuple<DateTime?, DateTime?>>();

            if (periodCount.HasValue)
            {
                if (!fromUtc.HasValue)
                {
                    fromUtc = dal.Context.Get_VoucherUsedOnUtc_Min().SingleOrDefault();
                    if (!fromUtc.HasValue)
                    {
                        return periodCountIntervals;
                    }
                }

                if (!toUtc.HasValue)
                {
                    toUtc = dal.Context.Get_VoucherUsedOnUtc_Max().Single();
                }

                var fromUtc_Temp = fromUtc.Value;

                while (fromUtc_Temp <= toUtc)
                {
                    var fromUtc_OnePeriodAdded = default(DateTime);

                    switch (periodCount)
                    {
                        case VoucherPeriodCount.Month:
                            fromUtc_OnePeriodAdded = fromUtc_Temp.AddMonths(1);
                            break;
                        case VoucherPeriodCount.Year:
                            fromUtc_OnePeriodAdded = fromUtc_Temp.AddYears(1);
                            break;
                        default:
                            throw new NotImplementedException("VoucherPeriodCount not implemented: " + periodCount);
                    }

                    var fromUtc_FirstDay_NextPeriod = new DateTime(fromUtc_OnePeriodAdded.Year, fromUtc_OnePeriodAdded.Month, 1);

                    var toUtc_Temp = fromUtc_FirstDay_NextPeriod.Subtract(new TimeSpan(1));

                    if (toUtc_Temp > toUtc)
                    {
                        toUtc_Temp = toUtc.Value;
                    }

                    periodCountIntervals.Add(new Tuple<DateTime?, DateTime?>(fromUtc_Temp, toUtc_Temp));

                    fromUtc_Temp = fromUtc_FirstDay_NextPeriod;
                }
            }
            else
            {
                periodCountIntervals.Add(new Tuple<DateTime?, DateTime?>(null, null));
            }

            return periodCountIntervals;
        }

        public PromotionalVoucherResult GetPromotionalVouchers(List<PromotionalVoucherRequest> rqList)
        {
            var result = new PromotionalVoucherResult();

            validatePromotionalRequest(rqList);

            foreach (var rq in rqList)
            {
                string salesAreaCode = "";
                var vouchers = dal.Context.USP_Search_PromotionalVouchers(rq.ValidityBeginUtc, rq.ValidityEndUtc, rq.ProductFamilyCode, salesAreaCode, rq.CompanyCode, rq.ArticleCode)
                        .Select(x => new Aruba.Business.ReadModel.Voucher.PromotionalVoucherResult.PromotionalVoucher()
                        {
                            RefCode = rq.RefCode,
                            Id = x.ID,
                            Code = x.Code,
                            ValidityBeginUtc = x.ValidityBEGINUtc,
                            ValidityEndUtc = x.ValidityENDUtc,
                            DiscountTypeID = x.DiscountTypeID,
                            DiscountValue = x.DiscountValue,
                            MaxNumberOfUses = x.MaxNumberOfUses
                        }
                        )
                        .ToList();

                if (vouchers != null)
                {
                    result.PromotionalVouchers.AddRange(vouchers);
                }
            }
            return result;

        }

        private void validatePromotionalRequest(List<PromotionalVoucherRequest> rqList)
        {
            //RefCode
            var doubleCodes = rqList.GroupBy(x => x.RefCode).Where(g => g.Count() > 1).Select(y => y.Key).Count();
            if (doubleCodes > 0) { throw new WorkflowOperationException(MessageCodesVoucher.ERR_GET_PROMOTIONAL_VOUCHERS_VALIDATION.AddPar("Not Unique RefCode")); }
            var missingCodes = rqList.Where(f => string.IsNullOrWhiteSpace(f.RefCode)).Count();
            if (missingCodes > 0) { throw new WorkflowOperationException(MessageCodesVoucher.ERR_GET_PROMOTIONAL_VOUCHERS_VALIDATION.AddPar("Missing RefCode")); }

            //Dates
            var nonValidDates = rqList.Where(d => d.ValidityBeginUtc == null || d.ValidityEndUtc == null || d.ValidityBeginUtc == DateTime.MinValue || d.ValidityEndUtc == DateTime.MinValue).Count();
            if (nonValidDates > 0) { throw new WorkflowOperationException(MessageCodesVoucher.ERR_GET_PROMOTIONAL_VOUCHERS_VALIDATION.AddPar("Missing Or Not Valid Dates")); }

            //ProductFamilyCode
            var missingFamilyCode = rqList.Where(f => string.IsNullOrWhiteSpace(f.ProductFamilyCode)).Select(y => y.RefCode).Count();
            if (missingFamilyCode > 0) { throw new WorkflowOperationException(MessageCodesVoucher.ERR_GET_PROMOTIONAL_VOUCHERS_VALIDATION.AddPar("Missing ProductFamilyCode")); }

            //CompanyCode
            var missingCompanyCode = rqList.Where(f => string.IsNullOrWhiteSpace(f.CompanyCode)).Select(y => y.RefCode).ToList();
            if (missingCompanyCode.Count > 0) { throw new WorkflowOperationException(MessageCodesVoucher.ERR_GET_PROMOTIONAL_VOUCHERS_VALIDATION.AddPar("Missing CompanyCode")); }
        }
    }

    public class ArubaOrderVoucherDiscount
    {
        public VoucherDiscountUsed VoucherDiscountUsed { get; set; }
        public List<Aruba.Business.DTO.ArubaOrderItem> ArubaOrderItems { get; set; }
        public decimal TotalDiscount { get; set; }
    }
}