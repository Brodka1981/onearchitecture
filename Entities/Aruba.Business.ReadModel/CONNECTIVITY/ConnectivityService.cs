using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ConnectivityService
    {
        public ConnectivityType ConnectivityType { get; set; }
        public int ServiceId { get; set; }
        public DateTime? ExpireDate { get; set; }
        public int? MonthToExpire { get; set; }
        public string ProductCode { get; set; }
        public string PriceListCode { get; set; }
        public string ActivationAddress { get; set; }
        public string ActivationAddressNumber { get; set; }
        public string ActivationCity { get; set; }
        public string ActivationBuildingId { get; set; }
        public bool RenewAsIs { get; set; }
        public string MigrationCode { get; set; }
        public List<ConnectivityServiceComponents> Components { get; set; }
    }

    public class ConnectivityServiceComponents
    {
        public int? ArticleId { get; set; }
        public string ProductCode { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal? FuturePrice { get; set; }
    }
}
