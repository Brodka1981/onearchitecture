using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Business.ReadModel.Voucher
{
    public class VoucherDiscountResult
    {
        public int VoucherID { get; set; }
        public int VoucherVersion { get; set; }
        public string VoucherDescription { get; set; }
        public string VoucherExternalCode { get; set; }
        public int? VoucherDiscountTypeID { get; set; }

        public decimal DiscountAmount { get; set; }
        public decimal NominalDiscountAmount { get; set; }
        public string DiscountArticleCode { get; set; }

        public string DiscountMessage { get; set; }
        public VoucherDiscountFailedReason? DiscountFailedReason { get; set; }

        public int? VoucherCampaignID { get; set; }
        public string VoucherCampaign { get; set; }

        public List<VoucherDiscountItem> DiscountItems { get; set; }

        public bool AppliedOnAllItems
        {
            get
            {
                return DiscountFailedReason == null && DiscountItems != null &&
                DiscountItems.All(di => di.DiscountItemFailedReason != null);
            }
        }

        public class VoucherDiscountItem
        {
            public string OrderItemCode { get; set; }
            public decimal DiscountAmount { get; set; }
            public string DiscountMessage { get; set; }
            public VoucherDiscountItemFailedReason? DiscountItemFailedReason { get; set; }
        }
    }
}
