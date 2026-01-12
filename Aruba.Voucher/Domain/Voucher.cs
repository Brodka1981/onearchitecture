using System;
using System.Linq;
using System.Collections.Generic;
using System.Linq;
using System.Text;




namespace Aruba.Voucher.Domain
{    
    [Serializable]
    public class Voucher
    {
        private readonly List<VoucherUse>  voucherUse_List;

        public Voucher()
        {
            this.voucherUse_List = new List<VoucherUse>();
        }
    
        public int ID { get; set; }
        public string Code { get; set; }

        public bool Deleted { get; set; }

        public bool AllowOnlyValidRangeRules { get; set; }
        public bool AllowOnlyCompanyRules { get; set; }
        public bool AllowOnlyLoginRules { get; set; }
        public bool AllowOnlySalesAreaRules { get; set; }
        public bool AllowOnlyProductTypeRules { get; set; }
        public bool AllowOnlyArticleRules { get; set; }  
        public bool AllowOnlyPurchaseTypeRules { get; set; }

        public List<VoucherValidityRangeRule> ValidityRangeRules { get; set; }
        public List<VoucherCompanyRule> CompanyRules { get; set; }
        public List<VoucherLoginRule> LoginRules { get; set; }
        public List<VoucherSalesAreaRule> SalesAreaRules { get; set; }
        public List<VoucherProductTypeRule> ProductTypeRules { get; set; }
        public List<VoucherArticleRule> ArticleRules { get; set; }       
        public List<VoucherPurchaseTypeRule> PurchaseTypeRules { get; set; }

        public VoucherDiscountRule DiscountRule { get; set; }
        public List<VoucherSpecificDiscountRule> SpecificDiscountRules { get; set; }

        public VoucherUse[] VoucherUses 
        {
            get
            {
                return voucherUse_List.ToArray();
            }
        }

        public Discount ApplyDiscount(Order order)
        {
            var voucherUseItem_List = new List<VoucherUseItem>();

            var discountItem_List = new List<DiscountItem>();
            var failedDiscountItem_List = new List<FailedDiscountItem>();

            //var discountFailedReason = default(Enums.VoucherDiscountFailedReason?);
            //var message = default(string);

            /* ValidityRangeRule */
            if ((this.AllowOnlyValidRangeRules && !this.ValidityRangeRules.Any(vrr => vrr.Allow && (vrr.ValidityBeginUtc <= DateTime.UtcNow && vrr.ValidityEndUtc >= DateTime.UtcNow))) ||
               (!this.AllowOnlyValidRangeRules && this.ValidityRangeRules.Any(vrr => !vrr.Allow && (vrr.ValidityBeginUtc <= DateTime.UtcNow && vrr.ValidityEndUtc >= DateTime.UtcNow))))
            {
                throw new VoucherNotAllowedException("ValidityRangeRule");
                //discountFailedReason = VoucherDiscountFailedReason.NotAllowed;
                //message = "ValidityRangeRule";
            }

            //if (discountFailedReason == null)
            //{ 
                /* CompanyRule */
                if ((this.AllowOnlyCompanyRules && !this.CompanyRules.Any(cr => cr.Allow && cr.CompanyID == order.CompanyID)) ||
                     (!this.AllowOnlyCompanyRules && this.CompanyRules.Any(cr => !cr.Allow && cr.CompanyID == order.CompanyID)))
                {
                    throw new VoucherNotAllowedException("CompanyRule");
                    //discountFailedReason = VoucherDiscountFailedReason.NotAllowed;
                    //message = "CompanyRule";
                }
            //}

            //if (discountFailedReason == null)
            //{
                /* LoginRule */
                if ((this.AllowOnlyLoginRules && !this.LoginRules.Any(lr => lr.Allow && lr.LoginID == order.LoginID && lr.CompanyID == order.CompanyID)) ||
                    (!this.AllowOnlyLoginRules && this.LoginRules.Any(lr => !lr.Allow && lr.LoginID == order.LoginID && lr.CompanyID == order.CompanyID)))
                {
                    throw new VoucherNotAllowedException("LoginRule");
                    //discountFailedReason = VoucherDiscountFailedReason.NotAllowed;
                    //message = "LoginRule";
                }
            //}

            //if (discountFailedReason == null)
            //{
                /* SalesAreaRule */
                if ((this.AllowOnlySalesAreaRules && !this.SalesAreaRules.Any(sar => sar.Allow && sar.SalesAreaCode == order.SalesAreaCode && sar.CompanyID == order.CompanyID)) ||
                    (!this.AllowOnlySalesAreaRules && this.SalesAreaRules.Any(sar => !sar.Allow && sar.SalesAreaCode == order.SalesAreaCode && sar.CompanyID == order.CompanyID)))
                {
                    throw new VoucherNotAllowedException("SalesAreaRule");
                    //discountFailedReason = VoucherDiscountFailedReason.NotAllowed;
                    //message = "SalesAreaRule";
                }
            //}

            //if (discountFailedReason == null)
            //{
                foreach (var orderItem in order.OrderItems)
                {
                    var failedDiscountItem = default(FailedDiscountItem);

                    /* ProductTypeRule */
                    if ((this.AllowOnlyProductTypeRules && !this.ProductTypeRules.Any(pfr => pfr.Allow && pfr.ProductTypeID == orderItem.ProductTypeID && pfr.CompanyID == order.CompanyID)) ||
                     (!this.AllowOnlyProductTypeRules && this.ProductTypeRules.Any(pfr => !pfr.Allow && pfr.ProductTypeID == orderItem.ProductTypeID && pfr.CompanyID == order.CompanyID)))
                    {
                        failedDiscountItem = new FailedDiscountItem
                        {
                            Reason = VoucherDiscountItemFailedReason.NotAllowed,
                            Message = "ProductTypeRule",
                            OrderItemID = orderItem.OrderItemID,
                        };
                    }

                    /* ArticleRule */
                    if ((this.AllowOnlyArticleRules && !this.ArticleRules.Any(ar => ar.Allow && ar.ArticleCode == orderItem.ArticleCode && ar.CompanyID == order.CompanyID)) ||
                        (!this.AllowOnlyArticleRules && this.ArticleRules.Any(ar => !ar.Allow && ar.ArticleCode == orderItem.ArticleCode && ar.CompanyID == order.CompanyID)))
                    {
                        failedDiscountItem = new FailedDiscountItem
                        {
                            Reason = VoucherDiscountItemFailedReason.NotAllowed,
                            Message = "ArticleRule",
                            OrderItemID = orderItem.OrderItemID,
                        };
                    }

                    /* PurchaseTypeRule */
                    if ((this.AllowOnlyPurchaseTypeRules && !this.PurchaseTypeRules.Any(ptr => ptr.Allow && ptr.PurchaseType == orderItem.PurchaseType)) ||
                       (!this.AllowOnlyPurchaseTypeRules && this.PurchaseTypeRules.Any(ptr => !ptr.Allow && ptr.PurchaseType == orderItem.PurchaseType)))
                    {
                        failedDiscountItem = new FailedDiscountItem
                        {
                            Reason = VoucherDiscountItemFailedReason.NotAllowed,
                            Message = "PurchaseTypeRule",
                            OrderItemID = orderItem.OrderItemID,
                        };
                    }

                    var discountRule = default(VoucherDiscountRule);

                    var discountAmount = default(decimal);
                    var limitedDiscountAmount = default(decimal?);

                    if (failedDiscountItem == null)
                    {
                        /* VoucherDiscountRule */
                        discountRule = this.SpecificDiscountRules
                            .Where(sdr =>
                                (sdr.CompanyID == null || sdr.CompanyID == order.CompanyID) &&
                                (sdr.LoginID == null || sdr.LoginID == order.LoginID) &&
                                (sdr.SalesAreaCode == null || sdr.SalesAreaCode == order.SalesAreaCode) &&
                                (sdr.ProductTypeID == null || sdr.ProductTypeID == orderItem.ProductTypeID) &&
                                (sdr.ArticleCode == null || sdr.ArticleCode == orderItem.ArticleCode) &&
                                (sdr.PurchaseType == null || sdr.PurchaseType == orderItem.PurchaseType) &&
                                (sdr.ValidityBeginUtc == null || sdr.ValidityBeginUtc <= DateTime.UtcNow) &&
                                (sdr.ValidityEndUtc == null || sdr.ValidityEndUtc >= DateTime.UtcNow))
                            .OrderByDescending(sdr => sdr.CompanyID)
                            .ThenByDescending(sdr => sdr.LoginID)
                            .ThenByDescending(sdr => sdr.SalesAreaCode)
                            .ThenByDescending(sdr => sdr.ProductTypeID)
                            .ThenByDescending(sdr => sdr.ArticleCode)
                            .ThenByDescending(sdr => sdr.PurchaseType)
                            .ThenByDescending(sdr => sdr.ValidityBeginUtc)
                            .ThenByDescending(sdr => sdr.ValidityEndUtc)
                            .Select(sdr => sdr.DiscountRule)
                            .FirstOrDefault();

                        if (discountRule == null)
                        {
                            discountRule = this.DiscountRule;
                        }
                       
                        try
                        {
                            discountAmount = discountRule.CalculateDiscountAmount(orderItem.Amount);                            
                        }
                        catch (VoucherDiscountLimitThresholdException voucherDiscountLimitThresholdException)
                        {
                            limitedDiscountAmount = voucherDiscountLimitThresholdException.MaxDiscount;
                            discountAmount = voucherDiscountLimitThresholdException.Discount;
                        }
                        catch (VoucherMaxNumberOfUsesReachedException voucherDiscountMaxNumberOfUsesReachedException)
                        {
                            failedDiscountItem = new FailedDiscountItem
                            {
                                Reason = VoucherDiscountItemFailedReason.MaxNumberOfUsesReached,
                                Message = voucherDiscountMaxNumberOfUsesReachedException.Message,
                                OrderItemID = orderItem.OrderItemID,
                            };
                        }
                        catch (VoucherMaxDiscountExceededException voucherMaxDiscountExceededException)
                        {
                            failedDiscountItem = new FailedDiscountItem
                            {
                                Reason =  VoucherDiscountItemFailedReason.MaxDiscountExceeded,
                                Message = voucherMaxDiscountExceededException.Message,
                                OrderItemID = orderItem.OrderItemID,
                            };
                        }
                        catch (VoucherMinDiscountedReachedException voucherMinDiscountedReachedException)
                        {
                            failedDiscountItem = new FailedDiscountItem
                            {
                                Reason = VoucherDiscountItemFailedReason.MinDiscountedReached,
                                Message = voucherMinDiscountedReachedException.Message,
                                OrderItemID = orderItem.OrderItemID,
                            };
                        }
                    }

                    if (failedDiscountItem == null)
                    {
                        if (limitedDiscountAmount.HasValue)
                        {
                            discountAmount = limitedDiscountAmount.Value;
                        }

                        voucherUseItem_List.Add(new VoucherUseItem
                        {
                            ID = Guid.NewGuid(),
                            ProductTypeID = orderItem.ProductTypeID,
                            ArticleCode = orderItem.ArticleCode,
                            PurchaseType = orderItem.PurchaseType,
                            Amount = orderItem.Amount,
                            //DiscountAmount = discountAmount, 
                            DiscountRule = discountRule,
                        });

                        var discountItem_Temp = discountItem_List
                            .Where(di => di.DiscountArticleCode == discountRule.DiscountArticleCode)
                            .SingleOrDefault();

                        if (discountItem_Temp != null)
                        {
                            var discountItemID_List = new List<string>(discountItem_Temp.OrderItemIDs);
                            discountItemID_List.Add(orderItem.OrderItemID);

                            discountItem_Temp.OrderItemIDs = discountItemID_List.ToArray();
                        }
                        else
                        {
                            discountItem_Temp = new DiscountItem();
                            discountItem_Temp.OrderItemIDs = new string[] { orderItem.OrderItemID };
                            discountItem_Temp.DiscountArticleCode = discountRule.DiscountArticleCode;

                            discountItem_List.Add(discountItem_Temp);
                        }

                        discountItem_Temp.DiscountAmount += discountAmount;
                          
                    }
                    else
                    {
                        failedDiscountItem_List.Add(failedDiscountItem);
                    }
                }
            //}

            if (voucherUseItem_List.Count > 0)
            {
                this.voucherUse_List.Add(new VoucherUse
                {
                    ID = Guid.NewGuid(),
                    VoucherID = this.ID,
                    CompanyID = order.CompanyID,
                    LoginID = order.LoginID,
                    SalesAreaCode = order.SalesAreaCode,
                    OrderCode = order.OrderCode,
                    VoucherUseItems = voucherUseItem_List,
                    UsedOnUtc = DateTime.UtcNow,                 
                });
            }

            return new Discount
            {
                //VoucherID = this.ID,
                //VoucherVersion = this.VoucherVersion,
                //FailedReason = discountFailedReason,
                //Message = message,
                DiscountItems = discountItem_List.ToArray(),
                FailedDiscountItems = failedDiscountItem_List.ToArray(),
            };
        }

        //public CalculateDiscountResult CalculateDiscount(CalculateDiscountCommand command)
        //{
        //    /* ValidityRangeRule */
        //    if ((this.AllowOnlyValidRangeRules && !this.ValidityRangeRules.Any(vrr => vrr.Allow && (vrr.ValidityBeginUtc <= DateTime.UtcNow && vrr.ValidityEndUtc >= DateTime.UtcNow))) ||
        //       (!this.AllowOnlyValidRangeRules && this.ValidityRangeRules.Any(vrr => !vrr.Allow && (vrr.ValidityBeginUtc <= DateTime.UtcNow && vrr.ValidityEndUtc >= DateTime.UtcNow))))
        //    {
        //        throw new VoucherDiscountFailedException(VoucherDiscountItemFailedReason.NotAllowed, "ValidityRange");
        //    }

        //    /* CompanyRule */
        //    if ((this.AllowOnlyCompanyRules && !this.CompanyRules.Any(cr => cr.Allow && cr.CompanyID == command.CompanyID)) ||
        //         (!this.AllowOnlyCompanyRules && this.CompanyRules.Any(cr => !cr.Allow && cr.CompanyID == command.CompanyID)))
        //    {
        //        throw new VoucherDiscountFailedException(VoucherDiscountItemFailedReason.NotAllowed, "Company");
        //    }

        //    /* LoginRule */
        //    if ((this.AllowOnlyLoginRules && !this.LoginRules.Any(lr => lr.Allow && lr.LoginID == command.LoginID && lr.CompanyID == command.CompanyID)) ||
        //        (!this.AllowOnlyLoginRules && this.LoginRules.Any(lr => !lr.Allow && lr.LoginID == command.LoginID && lr.CompanyID == command.CompanyID)))
        //    {
        //        throw new VoucherDiscountFailedException(VoucherDiscountItemFailedReason.NotAllowed, "Login");
        //    }

        //    /* SalesAreaRule */
        //    if ((this.AllowOnlySalesAreaRules && !this.SalesAreaRules.Any(sar => sar.Allow && sar.SalesAreaCode == command.SalesAreaCode && sar.CompanyID == command.CompanyID)) ||
        //        (!this.AllowOnlySalesAreaRules && this.SalesAreaRules.Any(sar => !sar.Allow && sar.SalesAreaCode == command.SalesAreaCode && sar.CompanyID == command.CompanyID)))
        //    {
        //        throw new VoucherDiscountFailedException(VoucherDiscountItemFailedReason.NotAllowed, "SalesArea");
        //    }

        //    /* ProductTypeRule */
        //    if ((this.AllowOnlyProductTypeRules && !this.ProductTypeRules.Any(pfr => pfr.Allow && pfr.ProductTypeID == command.ProductTypeID && pfr.CompanyID == command.CompanyID)) ||
        //     (!this.AllowOnlyProductTypeRules && this.ProductTypeRules.Any(pfr => !pfr.Allow && pfr.ProductTypeID == command.ProductTypeID && pfr.CompanyID == command.CompanyID)))
        //    {
        //        throw new VoucherDiscountFailedException(VoucherDiscountItemFailedReason.NotAllowed, "SalesArea");
        //    }

        //    /* ArticleRule */
        //    if ((this.AllowOnlyArticleRules && !this.ArticleRules.Any(ar => ar.Allow && ar.ArticleCode == command.ArticleCode && ar.CompanyID == command.CompanyID)) ||
        //        (!this.AllowOnlyArticleRules && this.ArticleRules.Any(ar => !ar.Allow && ar.ArticleCode == command.ArticleCode && ar.CompanyID == command.CompanyID)))
        //    {
        //        throw new VoucherDiscountFailedException(VoucherDiscountItemFailedReason.NotAllowed, "Article");
        //    }

        //    /* PurchaseTypeRule */
        //    if ((this.AllowOnlyPurchaseTypeRules && !this.PurchaseTypeRules.Any(ptr => ptr.Allow && ptr.PurchaseType == command.PurchaseType)) ||
        //       (!this.AllowOnlyPurchaseTypeRules && this.PurchaseTypeRules.Any(ptr => !ptr.Allow && ptr.PurchaseType == command.PurchaseType)))
        //    {
        //        throw new VoucherDiscountFailedException(VoucherDiscountItemFailedReason.NotAllowed, "PurchaseType");
        //    }

        //    /* VoucherDiscountRule */
        //    var discountRule = this.SpecificDiscountRules
        //        .Where(sdr =>
        //            (sdr.CompanyID == null || sdr.CompanyID == command.CompanyID) &&
        //            (sdr.LoginID == null || sdr.LoginID == command.LoginID) &&
        //            (sdr.SalesAreaCode == null || sdr.SalesAreaCode == command.SalesAreaCode) &&
        //            (sdr.ProductTypeID == null || sdr.ProductTypeID == command.ProductTypeID) &&
        //            (sdr.ArticleCode == null || sdr.ArticleCode == command.ArticleCode) &&
        //            (sdr.PurchaseType == null || sdr.PurchaseType == command.PurchaseType) &&
        //            (sdr.ValidityBeginUtc == null || sdr.ValidityBeginUtc <= DateTime.UtcNow) &&
        //            (sdr.ValidityEndUtc == null || sdr.ValidityEndUtc >= DateTime.UtcNow))
        //        .OrderByDescending(sdr => sdr.CompanyID)
        //        .ThenByDescending(sdr => sdr.LoginID)
        //        .ThenByDescending(sdr => sdr.SalesAreaCode)
        //        .ThenByDescending(sdr => sdr.ProductTypeID)
        //        .ThenByDescending(sdr => sdr.ArticleCode)
        //        .ThenByDescending(sdr => sdr.PurchaseType)
        //        .ThenByDescending(sdr => sdr.ValidityBeginUtc)
        //        .ThenByDescending(sdr => sdr.ValidityEndUtc)
        //        .Select(sdr=>sdr.DiscountRule)
        //        .FirstOrDefault();

        //    if (discountRule == null)
        //    {
        //        discountRule = this.DiscountRule;
        //    }

        //    var discountAmount = default(decimal);
        //    var limitedDiscountAmount = default(decimal?);

        //    try
        //    {
        //        discountAmount = discountRule.CalculateDiscount(command.Amount);
        //    }
        //    catch (VoucherDiscountLimitThresholdException voucherDiscountLimitThresholdException)
        //    {
        //        limitedDiscountAmount = voucherDiscountLimitThresholdException.MaxDiscount;
        //        discountAmount = voucherDiscountLimitThresholdException.Discount;
        //    }          

        //    return new CalculateDiscountResult 
        //    {
        //        DiscountAmount = discountAmount,
        //        LimitedDiscountAmount = limitedDiscountAmount,
        //        DiscountRule = discountRule,                
        //    };
        //}

        public bool AllPropertiesEquals(object obj)
        {
            if (base.Equals(obj))
            {
                return true;
            }

            var voucher = (Voucher)obj;

            if (this.ID != voucher.ID) return false;
            if (this.Deleted != voucher.Deleted) return false;
            if (this.Code != voucher.Code) return false;
            if (this.AllowOnlyValidRangeRules != voucher.AllowOnlyValidRangeRules) return false;            
            if (this.AllowOnlyCompanyRules != voucher.AllowOnlyCompanyRules) return false;
            if (this.AllowOnlyLoginRules != voucher.AllowOnlyLoginRules) return false;
            if (this.AllowOnlySalesAreaRules != voucher.AllowOnlySalesAreaRules) return false;
            if (this.AllowOnlyProductTypeRules != voucher.AllowOnlyProductTypeRules) return false;
            if (this.AllowOnlyArticleRules != voucher.AllowOnlyArticleRules) return false;
            if (this.AllowOnlyPurchaseTypeRules != voucher.AllowOnlyPurchaseTypeRules) return false;

            if (this.ValidityRangeRules.Count != voucher.ValidityRangeRules.Count) return false;

            foreach (var validityRangeRule in this.ValidityRangeRules)
            {
                if (!voucher.ValidityRangeRules.Any(vrr => vrr.Equals(validityRangeRule))) return false;
            }

            if (this.CompanyRules.Count != voucher.CompanyRules.Count) return false;

            foreach (var companyRule in this.CompanyRules)
            {
                if (!voucher.CompanyRules.Any(cr => cr.Equals(companyRule))) return false;
            }

            if (this.LoginRules.Count != voucher.LoginRules.Count) return false;

            foreach (var loginRule in this.LoginRules)
            {
                if (!voucher.LoginRules.Any(lr => lr.Equals(loginRule))) return false;
            }

            if (this.SalesAreaRules.Count != voucher.SalesAreaRules.Count) return false;

            foreach (var salesAreaRule in this.SalesAreaRules)
            {
                if (!voucher.SalesAreaRules.Any(sar => sar.Equals(salesAreaRule))) return false;
            }

            if (this.ProductTypeRules.Count != voucher.ProductTypeRules.Count) return false;

            foreach (var productTypeRule in this.ProductTypeRules)
            {
                if (!voucher.ProductTypeRules.Any(ptr => ptr.Equals(productTypeRule))) return false;
            }

            if (this.ArticleRules.Count != voucher.ArticleRules.Count) return false;

            foreach (var articleRule in this.ArticleRules)
            {
                if (!voucher.ArticleRules.Any(ar => ar.Equals(articleRule))) return false;
            }

            if (this.PurchaseTypeRules.Count != voucher.PurchaseTypeRules.Count) return false;

            foreach (var purchaseTypeRule in this.PurchaseTypeRules)
            {
                if (!voucher.PurchaseTypeRules.Any(ptr => ptr.Equals(purchaseTypeRule))) return false;
            }

            if ((this.DiscountRule == null && voucher.DiscountRule != null) ||
                (this.DiscountRule != null && voucher.DiscountRule == null) ||
                (!this.DiscountRule.Equals(voucher.DiscountRule)))
            {
                return false;
            }

            if (this.SpecificDiscountRules.Count != voucher.SpecificDiscountRules.Count) return false;

            foreach (var specificDiscountRule in this.SpecificDiscountRules)
            {
                if (!voucher.SpecificDiscountRules.Any(spr => spr.Equals(specificDiscountRule))) return false;
            }

            return true;
        }   

        //public class CalculateDiscountCommand
        //{
        //     public int CompanyID {get;set;}
        //     public int LoginID { get; set; }
        //     public string SalesAreaCode { get; set; }
        //     public int ProductTypeID { get; set; }
        //     public string ArticleCode { get; set; }
        //     public VoucherPurchaseType PurchaseType { get; set; }
        //     public decimal Amount { get; set; }
        //}

        //public class CalculateDiscountResult
        //{
        //    public decimal DiscountAmount {get;set;}
        //    public decimal? LimitedDiscountAmount { get; set; }
            
        //    public VoucherDiscountRule DiscountRule { get; set; }
        //}
    }

    [Serializable]
    public class VoucherSpecificDiscountRule
    {
        public int ID { get; set; }
        public int? CompanyID { get; set; }
        public int? LoginID { get; set; }
        public string SalesAreaCode { get; set; }
        public int? ProductTypeID { get; set; }
        public string ArticleCode { get; set; }

        public int? PurchaseTypeID { get; set; }
        public VoucherPurchaseType? PurchaseType 
        {
            get
            {
                return (VoucherPurchaseType?)this.PurchaseTypeID;
            }
            set
            {
                this.PurchaseTypeID = (int?)value;
            }
        }

        public DateTime? ValidityBeginUtc { get; set; }
        public DateTime? ValidityEndUtc { get; set; }

        public VoucherDiscountRule DiscountRule { get; set; }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                return true;
            }

            var voucherSpecificDiscountRule = (VoucherSpecificDiscountRule)obj;

            if (this.ID != voucherSpecificDiscountRule.ID) return false;
            if (this.CompanyID != voucherSpecificDiscountRule.CompanyID) return false;
            if (this.LoginID != voucherSpecificDiscountRule.LoginID) return false;
            if (this.SalesAreaCode != voucherSpecificDiscountRule.SalesAreaCode) return false;
            if (this.ProductTypeID != voucherSpecificDiscountRule.ProductTypeID) return false;       
            if (this.ArticleCode != voucherSpecificDiscountRule.ArticleCode) return false;
            if (this.PurchaseType != voucherSpecificDiscountRule.PurchaseType) return false;
            if (this.ValidityBeginUtc != voucherSpecificDiscountRule.ValidityBeginUtc) return false;
            if (this.ValidityEndUtc != voucherSpecificDiscountRule.ValidityEndUtc) return false;

            if ((this.DiscountRule == null && voucherSpecificDiscountRule.DiscountRule != null) || 
                (this.DiscountRule != null && voucherSpecificDiscountRule.DiscountRule == null) || 
                (!this.DiscountRule.Equals(voucherSpecificDiscountRule.DiscountRule)))
            {
                return false;
            }

            return true;
        }   
    }

   
    [Serializable]
    public class VoucherValidityRangeRule
    {
        public int ID { get; set; }
        public DateTime ValidityBeginUtc { get; set; }
        public DateTime ValidityEndUtc { get; set; }
        public bool Allow { get; set; }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                return true;
            }

            var voucherValidityRangeRule = (VoucherValidityRangeRule)obj;

            if (this.ID != voucherValidityRangeRule.ID) return false;
            if (this.ValidityBeginUtc != voucherValidityRangeRule.ValidityBeginUtc) return false;
            if (this.ValidityEndUtc != voucherValidityRangeRule.ValidityEndUtc) return false;
            if (this.Allow != voucherValidityRangeRule.Allow) return false;

            return true;
        }
    }

    [Serializable]
    public class VoucherPurchaseTypeRule
    {
        public int ID { get; set; }
        public int? PurchaseTypeID { get; set; }
        public VoucherPurchaseType? PurchaseType
        {
            get
            {
                return (VoucherPurchaseType?)this.PurchaseTypeID;
            }
            set
            {
                this.PurchaseTypeID = (int?)value;
            }
        }
        public bool Allow { get; set; }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                return true;
            }

            var voucherPurchaseTypeRule = (VoucherPurchaseTypeRule)obj;

            if (this.ID != voucherPurchaseTypeRule.ID) return false;
            if (this.PurchaseType != voucherPurchaseTypeRule.PurchaseType) return false;
            if (this.Allow != voucherPurchaseTypeRule.Allow) return false;

            return true;
        }
    }

    [Serializable]
    public class VoucherProductTypeRule
    {
        public int ID { get; set; }
        public int ProductTypeID { get; set; }
        public int CompanyID { get; set; }
        public bool Allow { get; set; }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                return true;
            }

            var voucherProductTypeRule = (VoucherProductTypeRule)obj;

            if (this.ID != voucherProductTypeRule.ID) return false;
            if (this.ProductTypeID != voucherProductTypeRule.ProductTypeID) return false;
            if (this.CompanyID != voucherProductTypeRule.CompanyID) return false;
            if (this.Allow != voucherProductTypeRule.Allow) return false;

            return true;
        }
    }

    [Serializable]
    public class VoucherArticleRule
    {
        public int ID { get; set; }
        public string ArticleCode { get; set; }
        public int CompanyID { get; set; }
        public bool Allow { get; set; }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                return true;
            }

            var voucherArticleRule = (VoucherArticleRule)obj;

            if (this.ID != voucherArticleRule.ID) return false;
            if (this.ArticleCode != voucherArticleRule.ArticleCode) return false;
            if (this.CompanyID != voucherArticleRule.CompanyID) return false;
            if (this.Allow != voucherArticleRule.Allow) return false;

            return true;
        }
    }

    [Serializable]
    public class VoucherSalesAreaRule
    {
        public int ID { get; set; }
        public string SalesAreaCode { get; set; }
        public int CompanyID { get; set; }
        public bool Allow { get; set; }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                return true;
            }

            var voucherSalesAreaRule = (VoucherSalesAreaRule)obj;

            if (this.ID != voucherSalesAreaRule.ID) return false;
            if (this.SalesAreaCode != voucherSalesAreaRule.SalesAreaCode) return false;
            if (this.CompanyID != voucherSalesAreaRule.CompanyID) return false;
            if (this.Allow != voucherSalesAreaRule.Allow) return false;

            return true;
        }
    }

    [Serializable]
    public class VoucherLoginRule
    {
        public int ID { get; set; }
        public int LoginID { get; set; }
        public int CompanyID { get; set; }
        public bool Allow { get; set; }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                return true;
            }

            var voucherLoginRule = (VoucherLoginRule)obj;

            if (this.ID != voucherLoginRule.ID) return false;
            if (this.LoginID != voucherLoginRule.LoginID) return false;
            if (this.CompanyID != voucherLoginRule.CompanyID) return false;
            if (this.Allow != voucherLoginRule.Allow) return false;

            return true;
        }
    }

    [Serializable]
    public class VoucherCompanyRule
    {
        public int ID { get; set; }
        public int CompanyID { get; set; }
        public bool Allow { get; set; }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                return true;
            }

            var voucherCompanyRule = (VoucherCompanyRule)obj;

            if (this.ID != voucherCompanyRule.ID) return false;
            if (this.CompanyID != voucherCompanyRule.CompanyID) return false;
            if (this.Allow != voucherCompanyRule.Allow) return false;

            return true;
        }
    }



}
