
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace Aruba.Voucher.Domain
{
    [Serializable]
    public class VoucherDiscountRule
    {
        public int ID { get; set; }
        public string DiscountArticleCode { get; set; }

        public int DiscountTypeID { get; set; }
        public VoucherDiscountType DiscountType
        {
            get
            {
                return (VoucherDiscountType)this.DiscountTypeID;
            }
            set
            {
                this.DiscountTypeID = (int)value;
            }
        }

        public decimal DiscountValue { get; set; }

        public int? MaxDiscountTypeID { get; set; }
        public VoucherDiscountType? MaxDiscountType
        {
            get
            {
                return (VoucherDiscountType?)this.MaxDiscountTypeID;
            }
            set
            {
                this.MaxDiscountTypeID = (int?)value;
            }
        }

        public decimal? MaxDiscountValue { get; set; }

        public int? MaxDiscountThresholdActionID { get; set; }
        public VoucherDiscountThresholdAction? MaxDiscountThresholdAction
        {
            get
            {
                return (VoucherDiscountThresholdAction?)this.MaxDiscountThresholdActionID;
            }
            set
            {
                this.MaxDiscountThresholdActionID = (int?)value;
            }
        }

        public int? MinDiscountedTypeID { get; set; }
        public VoucherDiscountType? MinDiscountedType
        {
            get
            {
                return (VoucherDiscountType?)this.MinDiscountedTypeID;
            }
            set
            {
                this.MinDiscountedTypeID = (int?)value;
            }
        }

        public decimal? MinDiscountedValue { get; set; }

        public int? MinDiscountedThresholdActionID { get; set; }
        public VoucherDiscountThresholdAction? MinDiscountedThresholdAction
        {
            get
            {
                return (VoucherDiscountThresholdAction?)this.MinDiscountedThresholdActionID;
            }
            set
            {
                this.MinDiscountedThresholdActionID = (int?)value;
            }
        }

        public int? MaxNumberOfUses { get; set; }
        public int CurrentNumberOfUses { get; set; }

        public int? SameLoginMaxNumberOfUses { get; set; }
        public int? SameLoginCurrentNumberOfUses { get; set; } 

        public decimal CalculateDiscountAmount(decimal amount)
        {
            //TODO : add to test
            if (this.SameLoginMaxNumberOfUses != null && this.SameLoginMaxNumberOfUses == this.SameLoginCurrentNumberOfUses)
            {
                throw new VoucherMaxNumberOfUsesReachedException("DiscountRuleID: " + this.ID + " - SameLoginMaxNumberOfUsesReached: " + this.SameLoginMaxNumberOfUses);
            }

            if (this.MaxNumberOfUses != null && this.MaxNumberOfUses == this.CurrentNumberOfUses)
            {
                throw new VoucherMaxNumberOfUsesReachedException("DiscountRuleID: " + this.ID + " - MaxNumberOfUsesReached: " + this.MaxNumberOfUses);
            }

            var discount = 0m;
            switch (this.DiscountType)
            {
                case VoucherDiscountType.Percentage:
                    discount = amount * this.DiscountValue;
                    break;
                case VoucherDiscountType.Fixed:
                    discount = this.DiscountValue;
                    break;
                default:
                    throw new NotImplementedException("DiscountType not implemented:" + this.DiscountType.ToString());
            }

            if (this.MaxDiscountType.HasValue)
            {
                var maxDiscount = 0m;
                switch (this.MaxDiscountType.Value)
                {
                    case VoucherDiscountType.Percentage:
                        maxDiscount = amount * this.MaxDiscountValue.Value;
                        break;
                    case VoucherDiscountType.Fixed:
                        maxDiscount = this.MaxDiscountValue.Value;
                        break;
                    default:
                        throw new NotImplementedException("MaxDiscountType not implemented:" + this.MaxDiscountType.ToString());
                }

                if (discount > maxDiscount)
                {
                    if (!this.MaxDiscountThresholdAction.HasValue || this.MaxDiscountThresholdAction.Value == VoucherDiscountThresholdAction.Fail)
                    {
                        throw new VoucherMaxDiscountExceededException("DiscountRuleID: " + this.ID + " - MaxDiscount: " + maxDiscount);
                    }
                    else if (this.MaxDiscountThresholdAction.Value == VoucherDiscountThresholdAction.Limit)
                    {
                        throw new VoucherMaxDiscountExceededLimitThresholdException(discount, maxDiscount, "DiscountRyleID: " + this.ID);
                    }
                    else
                    {
                        throw new NotImplementedException("VoucherDiscountThresholdAction not implemented: " + this.MaxDiscountThresholdAction);
                    }
                }
            }

            if (this.MinDiscountedType.HasValue)
            {
                var minDiscounted = 0m;
                switch (this.MinDiscountedType.Value)
                {
                    case VoucherDiscountType.Percentage:
                        minDiscounted = amount * this.MinDiscountedValue.Value;
                        break;
                    case VoucherDiscountType.Fixed:
                        minDiscounted = this.MinDiscountedValue.Value;
                        break;
                    default:
                        throw new NotImplementedException("MinDiscountedType not implemented:" + this.MinDiscountedType.ToString());
                }

                var maxDiscount = (amount - minDiscounted);
                if (discount > maxDiscount)
                {
                    if (!this.MinDiscountedThresholdAction.HasValue || this.MinDiscountedThresholdAction.Value == VoucherDiscountThresholdAction.Fail)
                    {
                        throw new VoucherMinDiscountedReachedException("DiscountRuleID: " + this.ID + " - MinDiscounted: " + minDiscounted);
                    }
                    else if (this.MinDiscountedThresholdAction.Value == VoucherDiscountThresholdAction.Limit)
                    {
                        throw new VoucherMinDiscountedReachedLimitThresholdException(discount, maxDiscount, minDiscounted, "DiscountRyleID: " + this.ID);
                    }
                    else
                    {
                        throw new NotImplementedException("VoucherDiscountThresholdAction not implemented: " + this.MaxDiscountThresholdAction);
                    }
                }
            }

            return discount;
        }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                return true;
            }

            var voucherDiscountRule = (VoucherDiscountRule)obj;

            if (this.ID != voucherDiscountRule.ID) return false;
            if (this.DiscountArticleCode != voucherDiscountRule.DiscountArticleCode) return false;
            if (this.DiscountType != voucherDiscountRule.DiscountType) return false;
            if (this.DiscountValue != voucherDiscountRule.DiscountValue) return false;
            if (this.MaxDiscountType != voucherDiscountRule.MaxDiscountType) return false;
            if (this.MaxDiscountValue != voucherDiscountRule.MaxDiscountValue) return false;
            if (this.MaxDiscountThresholdAction != voucherDiscountRule.MaxDiscountThresholdAction) return false;
            if (this.MinDiscountedType != voucherDiscountRule.MinDiscountedType) return false;
            if (this.MinDiscountedValue != voucherDiscountRule.MinDiscountedValue) return false;
            if (this.MinDiscountedThresholdAction != voucherDiscountRule.MinDiscountedThresholdAction) return false;
            if (this.MaxNumberOfUses != voucherDiscountRule.MaxNumberOfUses) return false;
            if (this.CurrentNumberOfUses != voucherDiscountRule.CurrentNumberOfUses) return false;

            return true;
        }
    }

}
