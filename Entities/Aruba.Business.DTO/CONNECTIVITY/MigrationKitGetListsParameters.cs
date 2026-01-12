using System;

namespace Aruba.Business.DTO
{
    public class MigrationKitGetListsParameters
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public string Name { get; set; }
        public int? ProviderId { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? LineServiceID { get; set; }
        public int? LineMigrationStatus { get; set; }
        public int? LineRegionId { get; set; }
        public string LineProviceCode { get; set; }
        public string LinePop { get; set; }
        public string LineSourceKit { get; set; }
        public int? LineSourceSvlan { get; set; }
        public int? LineSourceCvlan { get; set; }
        public string LineTargetKit { get; set; }
        public int? LineTargetSvlan { get; set; }
        public int? LineTargetCvlan { get; set; }
    }
}
