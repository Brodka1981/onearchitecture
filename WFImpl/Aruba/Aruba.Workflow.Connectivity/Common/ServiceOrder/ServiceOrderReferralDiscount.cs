using Aruba.Interfaces.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Common.ServiceOrder
{
    public class ServiceOrderReferralDiscount
    {
        private readonly List<AppliedReferral> appliedReferrals = new List<AppliedReferral>();

        public decimal DefinedAmount { get; private set; }
        public decimal? MaxOneTimeAmount { get; private set; }
        public int ReferralCampaignId { get; private set; }
        public string DiscountProductCode { get; private set; }

        public decimal AppliedAmount => appliedReferrals.Sum(referral => referral.AppliedAmount);

        private ServiceOrderReferralDiscount() { }

        public static ServiceOrderReferralDiscount Get(CatalogResolver catalogResolver, List<ReadModel.FiberServiceDiscountType> discountTypes, ReadModel.FiberService service, ReadModel.FiberServiceReferral baseReferral)
        {
            List<string> allowedDiscounts = discountTypes.Where(type => type.IsReferralCampaign && type.CampaignId == baseReferral.CampaignId && !type.IsVoucher && type.IsCustomApply).Select(discount => discount.DiscountCode).ToList();
            ReadModel.Catalog referralCatalog = catalogResolver.GetCatalog(baseReferral.PriceListCode);

            ReadModel.Discount referralDiscount = referralCatalog.ActiveDiscounts.SingleOrDefault(discount => allowedDiscounts.Contains(discount.DiscountCode) && discount.ProductCode == service.FiberServiceTypeCode
                && discount.PricingTypeID == (int)ReadModel.Enums.PricingType.Renew && discount.DiscountPrice.HasValue);

            if (referralDiscount == null) return null;

            ReadModel.FiberServiceDiscountType referralDiscountType = discountTypes.Single(type => type.DiscountCode == referralDiscount.DiscountCode);

            return new ServiceOrderReferralDiscount
            {
                DefinedAmount = referralDiscount.DiscountPrice.Value,
                MaxOneTimeAmount = referralDiscountType.MaxOneTimeAmount,
                ReferralCampaignId = referralDiscountType.CampaignId.Value,
                DiscountProductCode = referralDiscount.ProductCodeDiscount
            };
        }

        public void ApplyReferrals(List<ReadModel.FiberServiceReferral> serviceReferrals, decimal discountableAmount, bool isFullDiscountAllowed)
        {
            if (discountableAmount <= 0) return;

            List<ReadModel.FiberServiceReferral> referralsToProcess = serviceReferrals.Where(referral => referral.IsEffective && !referral.IsFinalized && referral.CampaignId == ReferralCampaignId).OrderBy(referral => referral.EffectiveOnUtc).ToList();
            if (referralsToProcess.Count == 0) return;

            decimal discountedAmount = 0;
            foreach (ReadModel.FiberServiceReferral referralToProcess in referralsToProcess)
            {
                decimal maxAmountToApply = discountableAmount - discountedAmount;
                decimal? amountToApply = GetAmountToApply(referralToProcess, maxAmountToApply, isFullDiscountAllowed);
                if (!amountToApply.HasValue) break;

                var appliedReferral = new AppliedReferral
                {
                    ReferralId = referralToProcess.ReferralId,
                    AppliedAmount = amountToApply.Value,
                    TotalAppliedAmount = referralToProcess.DiscountedAmount + amountToApply.Value
                };

                discountedAmount += appliedReferral.AppliedAmount;
                if (discountedAmount > discountableAmount || !isFullDiscountAllowed && discountedAmount == discountableAmount || MaxOneTimeAmount.HasValue && discountedAmount > MaxOneTimeAmount) break;

                appliedReferrals.Add(appliedReferral);

                if (discountedAmount == discountableAmount) break;
            }
        }

        public void UpdateReferralsBalance(DELIVERY_ModelInterface modelInterface, DateTime updatedOnUtc)
        {
            foreach (AppliedReferral referral in appliedReferrals)
            {
                bool isAmountLeft = referral.TotalAppliedAmount < DefinedAmount;

                modelInterface.SetFiberServiceReferralApplied(referral.ReferralId, referral.TotalAppliedAmount, isFinalized: !isAmountLeft, finalizedOnUtc: !isAmountLeft ? (DateTime?)updatedOnUtc : null);
            }
        }

        private decimal? GetAmountToApply(ReadModel.FiberServiceReferral referral, decimal maxAmount, bool isMaxAmountAllowed)
        {
            decimal amountToApply = DefinedAmount - referral.DiscountedAmount;
            if (amountToApply <= 0) return 0;

            if (MaxOneTimeAmount.HasValue)
            {
                amountToApply = Math.Min(amountToApply, MaxOneTimeAmount.Value);
            }

            if (amountToApply < maxAmount)
            {
                return amountToApply;
            }
            else if (isMaxAmountAllowed)
            {
                return maxAmount;
            }

            return null;
        }

        class AppliedReferral
        {
            public int ReferralId { get; set; }
            public decimal AppliedAmount { get; set; }
            public decimal TotalAppliedAmount { get; set; }
        }
    }
}