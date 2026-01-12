using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.ReadModel.Voucher
{
    public class GetVoucherHistoryResult
    {
        // public int Count { get; set; }
        public int VoucherID { get; set; }
        public List<VoucherHistoryResult> VoucherHistory { get; set; }
    }

    public class VoucherHistoryResult
    {
        public int VoucherVersion { get; set; }
        public string VoucherJSON { get; set; }
        public System.DateTime HistorizedOnUtc { get; set; }
        public string HistorizedBy { get; set; }
        public int VoucherHistoryActionID { get; set; }
    }
}
