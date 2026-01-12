using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractMultiOrderInfoResult
    {
        public int? CurrentPage { get; set; }

        public int TotalRecord { get; set; }

        public List<CommercialContractMultiOrderInfo> MultiOrders { get; set; }
    }
}