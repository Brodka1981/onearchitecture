using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DeliveryServiceOrderLine
    {
        public bool         IsCanceled { get; set; }
        public bool         IsProcessed { get; set; }
        public DateTime?    ProcessedOn { get; set; }
        public int?         SalesTypeId { get; set; }
        public string       SalesTypeDescription { get; set; }
        public bool         IsRenewal { get; set; }
        public bool         IsUpgradeOrDowngrade { get; set; }
        public bool         IsPaid { get; set; }
        public string       ServiceSqlTableLink { get; set; }
        public DateTime?    ServiceStartsOn { get; set; }
        public DateTime?    ServiceEndsOn { get; set; }
        public int?         BundleId { get; set; }
        public int?         OrderedBundleId { get; set; }
        public int?         ItemId { get; set; }
        public int?         BundleItemId { get; set; }
        public int          UniqueItemId { get; set; }
        public string       ItemDescription { get; set; }
        public int          Quantity { get; set; }
        public int          Duration { get; set; }
        public decimal?     Price { get; set; }
        public int?         PaymentId { get; set; }
        public int?         PaymentTypeId { get; set; }
        public DateTime?    PaymentDate { get; set; }
        public int?         ConversionTypeId { get; set; }
        public int?         ServiceLinkId { get; set; }
        public int          OrderId { get; set; }
    }
}
