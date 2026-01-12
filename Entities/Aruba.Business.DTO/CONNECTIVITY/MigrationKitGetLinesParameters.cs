using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.DTO
{
    public class MigrationKitGetLinesParameters
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int ListId { get; set; }
        public int? ServiceId { get; set; }
        public ConnectivityServiceStatus? ServiceStatus { get; set; }
        public int? MigrationStatus { get; set; }
        public int? RegionId { get; set; }
        public string ProviceCode { get; set; }
        public string Pop { get; set; }
        public string SourceKit { get; set; }
        public int? SourceSvlan { get; set; }
        public int? SourceCvlan { get; set; }
        public string TargetKit { get; set; }
        public int? TargetSvlan { get; set; }
        public int? TargetCvlan { get; set; }
    }
}
