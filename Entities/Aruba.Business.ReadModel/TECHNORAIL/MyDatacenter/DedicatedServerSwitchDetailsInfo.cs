using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerSwitchDetailsInfo
    {
        public int Id { get; set; }
        public int LoginID { get; set; }
        public int? CustomerID { get; set; }
        public string Name { get; set; }
        public string CustomName { get; set; }
        public int StatusTypeID { get; set; }
        public DateTime? DateFirstOrder { get; set; }
        public string PriceListCode { get; set; }
        public bool EnableAutoRenew { get; set; }
        public int? AutoRenewFrequencyDuration { get; set; }
        public bool IsActive { get; set; }
        public bool Staccato { get; set; }
        public bool Spianato { get; set; }
        public int? DeviceID { get; set; }
        public int? DeviceType { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpiringDate { get; set; }
        public DateTime? NextRenewDate { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? MonthlyUnitPrice { get; set; }
        public decimal? FutureUnitPrice { get; set; }
        public int? LastOrderDuration { get; set; }
        public DateTime? DateOffLine { get; set; }             
        public int ArticleID { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public bool HasUnevadedItems { get; set; }

        #region swaas properties
        public bool IsSwaas { get; set; }
        public string SwaasUsername { get; set; }
        public int? SwaasMaxAvailability { get; set; }

        #endregion swaas properties

        public List<MyDatacenterProjectLite> IncludedInDataCenters { get; set; } = new List<MyDatacenterProjectLite>();
        public List<LinkedDedicatedServer> LinkedDedicatedServers { get; set; } = new List<LinkedDedicatedServer>();
        public CustomPriceListInfo CustomPriceListInfo { get; set; }
    }
}
