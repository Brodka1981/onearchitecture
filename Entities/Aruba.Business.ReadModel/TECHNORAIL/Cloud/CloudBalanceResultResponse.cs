using System;

namespace Aruba.Business.ReadModel
{
    /// <summary>
    /// A simple wrapper to the class WsAdminMaster::BalancePaidResourcesInfoExtended
    /// </summary>
    public class CustomerCloudBalanceResultResponse
    {
        public decimal? TotalAmount { get; set; }
        public decimal? Exceedance { get; set; }
        public decimal? AccountBalance { get; set; }
        public decimal? VirtualAmount { get; set; }
        public decimal? BalancedAmount { get; set; }
        public CustomerCloudUserResourceExtended[] UserResources { get; set; }

        public static readonly CustomerCloudBalanceResultResponse EmptyResponse = new CustomerCloudBalanceResultResponse { UserResources = new CustomerCloudUserResourceExtended[] { } };
    }

    /// <summary>
    /// A simple wrapper to the class WsAdminMaster::UserResourceExtended
    /// </summary>
    public class CustomerCloudUserResourceExtended
    {
        public CustomerCloudBalancePeriod BalancePeriod { get; set; }
        public int? DataCenterId { get; set; }
        public int? ResourceId { get; set; }
        public string Type { get; set; }
        public int? ProductId { get; set; }
        public string ProductDescription { get; set; }
        public decimal Amount { get; set; }
    }

    /// <summary>
    /// A simple wrapper to the class WsAdminMaster::BalPeriod
    /// </summary>
    public class CustomerCloudBalancePeriod
    {
        public DateTime? BeginField { get; set; }
        public DateTime? EndField { get; set; }
    }
}
