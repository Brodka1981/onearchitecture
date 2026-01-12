using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.Voucher
{
    public class GetVoucherUsesCountResult
    {
        public List<UsesCount> UsesCounts { get; set; }

        public class UsesCount
        {
            public DateTime? FirstDateOfPeriod { get; set; }
            public int Count { get; set; }
        }
    }
}
