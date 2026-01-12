using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SendMailForOrderInfo
    {
        public int IDOrder { get; set; }
        public int? PaymentID { get; set; }
        public int CustomerID { get; set; }
        public decimal OrderVatValue { get; set; }
        public List<ProductInfo> ListOfProducts { get; set; }
        public bool IsRenewal { get; set; }
        public string ServerName { get; set; }
        public VoucherUsedDetails VoucherDetails { get; set; }
        public List<DiscountApplied> DiscountApplied { get; set; }
        public int? ServerID { get; set; }
        public int? ServiceID { get; set; }
        public int Duration { get; set; }
        public int? AdjustUpgradeDuration { get; set; }
        public DateTime? ExpirationDate { get; set; }
    }
}
