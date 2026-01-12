using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Common.ServiceOrder
{
    public class ServiceOrderDiscountMatcher
    {
        private readonly COMM_ReadModelInterface commReadModelInterface;
        private readonly ServiceOrderDiscountMatchingContext matchingContext;

        private Func<string, bool> appliedDiscountsFilter = discountCode => true;

        public ServiceOrderDiscountMatcher(COMM_ReadModelInterface commReadModelInterface, ServiceOrderDiscountMatchingContext context)
        {
            this.commReadModelInterface = commReadModelInterface;
            matchingContext = context;
        }

        public List<DiscountToApply> GetFirstPurchaseDiscounts(List<ServiceOrderItem> serviceOrderItems)
        {
            var discountContextsToApply = new List<string> { null };
            discountContextsToApply.AddRange(matchingContext.DiscountContexts);

            return GetDiscountsToApply(serviceOrderItems, matchingContext.OrderDuration, discountContextsToApply).Where(discount => appliedDiscountsFilter(discount.DiscountCode)).ToList();
        }

        public List<DiscountToApply> GetRenewDiscounts(List<ServiceOrderItem> serviceOrderItems)
        {
            var discountContextsToApply = new List<string> { null }; // standard recurring discounts with Context = null
            discountContextsToApply.AddRange(matchingContext.AppliedDiscounts.Where(discount => !discount.IsVoucher).Select(discount => discount.DiscountCode)); // contextual recurring discounts with Context = discount code of first purchase recurring discount

            List<DiscountToApply> regularDiscountsToApply = GetDiscountsToApply(serviceOrderItems, matchingContext.OrderDuration, discountContextsToApply);
            List<DiscountToApply> recurringDiscountsToApply = GetRecurringDiscountsToApply(regularDiscountsToApply);
            List<DiscountToApply> voucherDiscountsToApply = GetRenewVoucherDiscounts(serviceOrderItems, recurringDiscountsToApply);

            return recurringDiscountsToApply.Concat(voucherDiscountsToApply).ToList();
        }

        public List<DiscountToApply> GetFirstPurchaseVoucherDiscounts(string voucherDiscountContext, List<ServiceOrderItem> serviceOrderItems, List<DiscountToApply> regularDiscountsToApply)
        {
            return GetVoucherDiscounts(serviceOrderItems, regularDiscountsToApply, new List<string> { voucherDiscountContext }, isRenew: false).Where(discount => appliedDiscountsFilter(discount.DiscountCode)).ToList();
        }

        public List<DiscountToApply> GetRenewVoucherDiscounts(List<ServiceOrderItem> serviceOrderItems, List<DiscountToApply> regularDiscountsToApply)
        {
            List<string> discountContextsToApply = matchingContext.AppliedDiscounts.Where(discount => discount.IsVoucher).Select(discount => discount.DiscountCode).ToList();
            if (discountContextsToApply.Count == 0) return new List<DiscountToApply>();

            return GetVoucherDiscounts(serviceOrderItems, regularDiscountsToApply, discountContextsToApply, isRenew: true);
        }

        public List<ReadModel.Discount> GetFirstPurchaseBundlingDiscounts(ReadModel.Catalog catalog, List<ReadModel.FiberServiceDiscountType> discountTypes)
        {
            List<ReadModel.Discount> allBundlingDiscounts = catalog.ActiveDiscounts.Where(discount => discountTypes.Any(discountType => discountType.DiscountCode == discount.DiscountCode && discountType.IsBundle) && appliedDiscountsFilter(discount.DiscountCode)).ToList();
            if (allBundlingDiscounts.Count == 0) return new List<ReadModel.Discount>();

            var matchedBundlingDiscounts = new List<ReadModel.Discount>();

            var discountContexts = new List<string> { null };
            discountContexts.AddRange(matchingContext.DiscountContexts);

            List<string> allBundledProductCodes = allBundlingDiscounts.Select(discount => discount.ProductCode).Distinct().ToList();
            foreach (string productCode in allBundledProductCodes)
            {
                foreach (var pricingType in new[] { ReadModel.Enums.PricingType.FirstPurchase, ReadModel.Enums.PricingType.Activation })
                {
                    List<string> matchedDiscountCodes = commReadModelInterface.GetItemsDiscountByContexts(
                        discounts: allBundlingDiscounts,
                        contexts: discountContexts,
                        productCode: productCode,
                        productCategoryCode: null,
                        pricingTypeId: (int)pricingType,
                        duration: matchingContext.OrderDuration,
                        quantity: 1,
                        unitPrice: 0,
                        provisioningParameters: null
                    ).Select(discountItem => discountItem.AppliedDiscountCode).ToList();

                    matchedBundlingDiscounts.AddRange(allBundlingDiscounts.Where(discount => matchedDiscountCodes.Contains(discount.DiscountCode)));
                }
            }

            return matchedBundlingDiscounts;
        }

        public void DisableFirstPurchasePromotions(List<ReadModel.FiberServiceDiscountType> discountTypes)
        {
            appliedDiscountsFilter = discountCode => discountTypes.Any(discountType => discountType.DiscountCode == discountCode && !discountType.IsReferralCampaign && (!discountType.IsPromo || discountType.IsVoucher));
        }

        private List<DiscountToApply> GetVoucherDiscounts(List<ServiceOrderItem> serviceOrderItems, List<DiscountToApply> regularDiscountsToApply, List<string> voucherDiscountContexts, bool isRenew)
        {
            var voucherDiscountsToApply = new List<DiscountToApply>();

            for (int orderRelativeMonth = 1; orderRelativeMonth <= matchingContext.OrderDuration; orderRelativeMonth++)
            {
                foreach (ServiceOrderItem item in serviceOrderItems)
                {
                    decimal itemDiscountAmount = regularDiscountsToApply.Where(discount => discount.ProductCode == item.Product.ProductCode && discount.IsOneTime == item.IsOneTime && (discount.Duration ?? 1) >= orderRelativeMonth).Sum(discount => discount.UnitaryAmount);
                    decimal itemPrice = Math.Max(item.Price - itemDiscountAmount, 0);

                    List<DiscountToApply> itemVoucherDiscounts = GetItemDiscountsToApply(item, matchingContext.OrderDuration, voucherDiscountContexts, itemPrice, isVoucher: true);
                    if (isRenew)
                    {
                        itemVoucherDiscounts = GetRecurringDiscountsToApply(itemVoucherDiscounts);
                    }

                    foreach (DiscountToApply itemVoucherDiscount in itemVoucherDiscounts)
                    {
                        if ((itemVoucherDiscount.Duration ?? 1) >= orderRelativeMonth)
                        {
                            DiscountToApply discountToApply = voucherDiscountsToApply.SingleOrDefault(discount => discount.DiscountCode == itemVoucherDiscount.DiscountCode);

                            if (discountToApply != null)
                            {
                                discountToApply.Amount += Math.Min(itemVoucherDiscount.UnitaryAmount, itemPrice);
                                discountToApply.Duration = orderRelativeMonth;
                            }
                            else
                            {
                                itemVoucherDiscount.Amount = Math.Min(itemVoucherDiscount.UnitaryAmount, itemPrice);
                                itemVoucherDiscount.Duration = orderRelativeMonth;
                                voucherDiscountsToApply.Add(itemVoucherDiscount);
                            }
                        }
                    }
                }
            }

            return voucherDiscountsToApply.Where(discount => discount.Amount > 0 || discount.RecurringApplicabilityDuration.HasValue).ToList();
        }

        private List<DiscountToApply> GetDiscountsToApply(List<ServiceOrderItem> serviceOrderItems, int orderDuration, List<string> discountContexts = null)
        {
            var discountsToApply = new List<DiscountToApply>();

            foreach (ServiceOrderItem item in serviceOrderItems)
            {
                discountsToApply.AddRange(GetItemDiscountsToApply(item, orderDuration, discountContexts));
            }

            return discountsToApply;
        }

        private List<DiscountToApply> GetDiscountsToApply(List<ServiceOrderItem> serviceOrderItems, int orderDuration, Func<ServiceOrderItem, string> discountContextMapper)
        {
            var discountsToApply = new List<DiscountToApply>();

            foreach (ServiceOrderItem item in serviceOrderItems)
            {
                string discountContext = discountContextMapper(item);

                discountsToApply.AddRange(GetItemDiscountsToApply(item, orderDuration, new List<string> { discountContext }));
            }

            return discountsToApply;
        }

        private List<DiscountToApply> GetItemDiscountsToApply(ServiceOrderItem item, int orderDuration, List<string> discountContexts, decimal? itemPrice = null, bool isVoucher = false)
        {
            var discountsToApply = new List<DiscountToApply>();
            decimal unitaryPrice = itemPrice ?? item.Price;

            List<ReadModel.DiscountItem> itemDiscounts = commReadModelInterface.GetItemsDiscountByContexts(item.Catalog.ActiveDiscounts, item.Product.ProductCode, item.Product.CategoryCode, orderDuration, 1, unitaryPrice, null, (int)item.PricingType, discountContexts);
            foreach (ReadModel.DiscountItem itemDiscount in itemDiscounts)
            {
                ReadModel.Discount discount = item.Catalog.ActiveDiscounts.Single(d => d.DiscountCode == itemDiscount.AppliedDiscountCode);

                decimal discountedPrice = unitaryPrice;

                if (discount.DiscountRate == 0 && discount.DiscountPrice.HasValue) // fixed price
                {
                    discountedPrice = discount.DiscountPrice.Value;
                }
                else if (discount.DiscountPrice.HasValue)
                {
                    discountedPrice = unitaryPrice - discount.DiscountPrice.Value;
                }
                else if (discount.DiscountRate.HasValue)
                {
                    decimal discountAmount = Math.Round(unitaryPrice * discount.DiscountRate.Value, 2, MidpointRounding.AwayFromZero); // prices and discounts in CommSys are stored with 2 decimal places precision, so to avoid rounding problems discount amount calculated from discount rate must also use only 2 decimal places
                    discountedPrice = unitaryPrice - discountAmount;
                }

                discountedPrice = Math.Max(discountedPrice, 0);

                int? appliedDuration = itemDiscount.AppliedOnDuration ?? (item.IsOneTime ? null : (int?)orderDuration);
                decimal appliedAmount = Math.Max(unitaryPrice - discountedPrice, 0);
                decimal totalAppliedAmount = appliedAmount * (appliedDuration ?? 1);

                discountsToApply.Add(new DiscountToApply
                {
                    DiscountCode = discount.DiscountCode,
                    DiscountProductCode = discount.ProductCodeDiscount,
                    DiscountContext = discount.Context,
                    UnitaryAmount = appliedAmount,
                    Amount = totalAppliedAmount,
                    Duration = appliedDuration,
                    RecurringApplicabilityDuration = discount.RecurringApplicabilityDuration,
                    ProductCode = item.Product.ProductCode,
                    IsOneTime = item.IsOneTime,
                    IsVoucher = isVoucher
                });
            }

            return discountsToApply;
        }

        private List<DiscountToApply> GetRecurringDiscountsToApply(List<DiscountToApply> allDiscountsToApply)
        {
            var recurringDiscountsToApply = new List<DiscountToApply>();

            foreach (DiscountToApply discountToApply in allDiscountsToApply)
            {
                ReadModel.FiberServiceAppliedDiscount appliedDiscount = matchingContext.AppliedDiscounts.SingleOrDefault(discount => discount.DiscountCode == (discountToApply.DiscountContext ?? discountToApply.DiscountCode));
                int appliedDuration = appliedDiscount?.AppliedDuration ?? 0;

                if (!discountToApply.RecurringApplicabilityDuration.HasValue || appliedDuration < discountToApply.RecurringApplicabilityDuration.Value)
                {
                    if (discountToApply.RecurringApplicabilityDuration.HasValue && discountToApply.Duration.HasValue)
                    {
                        int remainingApplyDuration = discountToApply.RecurringApplicabilityDuration.Value - appliedDuration;
                        if (discountToApply.Duration.Value > remainingApplyDuration)
                        {
                            discountToApply.Duration = remainingApplyDuration;
                            discountToApply.Amount = discountToApply.UnitaryAmount * remainingApplyDuration;
                        }
                    }

                    recurringDiscountsToApply.Add(discountToApply);
                }
            }

            return recurringDiscountsToApply;
        }
    }

    public class ServiceOrderDiscountMatchingContext
    {
        public string MainProductCode { get; set; }
        public int OrderDuration { get; set; }
        public List<ReadModel.FiberServiceAppliedDiscount> AppliedDiscounts { get; set; }

        public static ServiceOrderDiscountMatchingContext FromService(ReadModel.FiberService service, List<ReadModel.FiberServiceAppliedDiscount> appliedDiscounts) => new ServiceOrderDiscountMatchingContext
        {
            MainProductCode = service.FiberServiceTypeCode,
            OrderDuration = service.Duration,
            AppliedDiscounts = appliedDiscounts
        };

        public static ServiceOrderDiscountMatchingContext FromConnectivityOrder(DTO.ConnectivityOrder order) => new ServiceOrderDiscountMatchingContext
        {
            MainProductCode = order.ProductCode,
            OrderDuration = order.Duration,
            AppliedDiscounts = null
        };

        public ServiceOrderDiscountMatcher GetMatcher(COMM_ReadModelInterface commReadModelInterface) => new ServiceOrderDiscountMatcher(commReadModelInterface, this);

        public List<string> DiscountContexts => new List<string> { MainProductDependentDiscountContext };

        private string MainProductDependentDiscountContext => $"@FOR:{MainProductCode}";
    }

    public class DiscountToApply
    {
        public string DiscountCode { get; set; }
        public string DiscountProductCode { get; set; }
        public string DiscountContext { get; set; }
        public decimal UnitaryAmount { get; set; }
        public decimal Amount { get; set; }
        public int? Duration { get; set; }
        public int? RecurringApplicabilityDuration { get; set; }
        public string ProductCode { get; set; }
        public bool IsOneTime { get; set; }
        public bool IsVoucher { get; set; }
    }
}