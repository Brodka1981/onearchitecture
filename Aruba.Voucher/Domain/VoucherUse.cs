using System;
using System.Linq;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace Aruba.Voucher.Domain
{
    [Serializable]
    public class VoucherUse
    {
        public Guid ID { get; set; }

        public int VoucherID { get; set; }

        public int CompanyID { get; set; }
        public int LoginID { get; set; }
        public string SalesAreaCode { get; set; }

        public string OrderCode { get; set; }

        public DateTime UsedOnUtc { get; set; }

        public List<VoucherUseItem> VoucherUseItems { get; set; }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                return true;
            }

            var vucherUse = (VoucherUse)obj;

            if (this.ID != vucherUse.ID) return false;
            if (this.VoucherID != vucherUse.VoucherID) return false;
            if (this.CompanyID != vucherUse.CompanyID) return false;
            if (this.LoginID != vucherUse.LoginID) return false;
            if (this.OrderCode != vucherUse.OrderCode) return false;
            if (this.UsedOnUtc != vucherUse.UsedOnUtc) return false;

            if (this.VoucherUseItems.Count != vucherUse.VoucherUseItems.Count) return false;

            foreach (var voucherUseItem in this.VoucherUseItems)
            {
                if (!vucherUse.VoucherUseItems.Any(vrr => vrr.Equals(voucherUseItem))) return false;
            }

            return true;
        }

    }

    [Serializable]
    public class VoucherUseItem
    {
        public Guid ID { get; set; }

        public int ProductTypeID { get; set; }
        public string ArticleCode { get; set; }

        public int PurchaseTypeID { get; set; }
        public VoucherPurchaseType PurchaseType 
        {
            get
            {
                return (VoucherPurchaseType)this.PurchaseTypeID;
            }
            set 
            {
                this.PurchaseTypeID = (int)value;
            }
        }

        public decimal Amount { get; set; }

        public VoucherDiscountRule DiscountRule { get; set; }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                return true;
            }

            var voucherUseItem = (VoucherUseItem)obj;

            if (this.ID != voucherUseItem.ID) return false;
            if (this.ProductTypeID != voucherUseItem.ProductTypeID) return false;
            if (this.ArticleCode != voucherUseItem.ArticleCode) return false;
            if (this.PurchaseType != voucherUseItem.PurchaseType) return false;
            if (this.Amount != voucherUseItem.Amount) return false;

            if ((this.DiscountRule != null && voucherUseItem.DiscountRule == null) ||
                (this.DiscountRule == null && voucherUseItem.DiscountRule != null) ||
                (!this.DiscountRule.Equals(voucherUseItem.DiscountRule)))
            {
                return false;
            }

            return true;
        }

        //public decimal DiscountAmount { get; set; }
    }

}
