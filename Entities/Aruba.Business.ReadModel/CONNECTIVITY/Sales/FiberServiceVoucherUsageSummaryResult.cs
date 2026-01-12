using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceVoucherUsageSummaryResult
    {
        public int? CurrentPage { get; set; }
        public int TotalRecord { get; set; }
        public List<FiberServiceVoucherUsageSummary> VouchersUsageSummary { get; set; }
    }

    public class FiberServiceVoucherUsageSummary
    {
        public int OrderId { get; set; }
        public string CampaignCode { get; set; }
        public string CampaignDescription { get; set; }
        public string Affiliated { get; set; }
        public string VoucherCode { get; set; }
        public ConnectivityServiceStatus ConnectivityStatus { get; set; }
        public DateTime OrderDateUtc { get; set; }
        public DateTime? ActivationDateUtc { get; set; }
    }
}