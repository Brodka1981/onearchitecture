
using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class DcServiceOrderResult : OrderResult
    {
        public string ServerName { get; set; }
        public DcServiceType DcServiceType { get; set; }

        public Voucher.UsedVoucherDiscount VoucherUsed { get; set; }

        public bool hasAIFrameworkOS { get; set; }
    }
}
