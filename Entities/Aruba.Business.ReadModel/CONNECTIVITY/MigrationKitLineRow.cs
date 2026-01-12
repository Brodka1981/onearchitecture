using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MigrationKitLineRow
    {
        public int MigrationKitLineId { get; set; }
        public int MigrationKitListId { get; set; }
        public int FiberServiceId { get; set; }
        public int WorkOrderId { get; set; }
        public int? FiberServiceWorkOrderStatusId { get; set; }
        public int RegionId { get; set; }
        public string ProvinceCode { get; set; }
        public string Pop { get; set; }
        public string SourceKit { get; set; }
        public int SourceSvlan { get; set; }
        public int SourceCvlan { get; set; }
        public string TargetKit { get; set; }
        public int? TargetSvlan { get; set; }
        public int? TargetCvlan { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedByUser { get; set; }
        public DateTime? LastModifiedOnUtc { get; set; }
        public string LastModifiedByUser { get; set; }
    }
}
