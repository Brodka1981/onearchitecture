using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class MigrationKitGetLinesResponse
    {
        public int CurrentPage { get; set; }
        public int TotalLines { get; set; }
        public List<MigrationKitLine> Lines { get; set; }
    }

    public class MigrationKitLine
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public int ServiceStatus { get; set; }
        public int? WorkOrderId { get; set; }
        public int MigrationStatus { get; set; }
        public int AttemptsCount { get; set; }
        public int RegionId { get; set; }
        public string ProvinceCode { get; set; }
        public string Pop { get; set; }
        public string SourceKit { get; set; }
        public int SourceSvlan { get; set; }
        public int SourceCvlan { get; set; }
        public string TargetKit { get; set; }
        public int TargetSvlan { get; set; }
        public int TargetCvlan { get; set; }
        public DateTime? LastModifiedDate { get; set; }
    }
}
