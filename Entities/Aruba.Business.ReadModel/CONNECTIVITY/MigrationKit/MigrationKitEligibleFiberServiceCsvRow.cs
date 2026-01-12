namespace Aruba.Business.ReadModel.CONNECTIVITY.MigrationKit
{
    public class MigrationKitEligibleFiberServiceCsvRow
    {
        public int ProviderId { get; set; }
        public int? OrderId { get; set; }
        public int ServiceId { get; set; }
        public string Region { get; set; }
        public string Province { get; set; }
        public string Pop { get; set; }
        public string SourceKit { get; set; }
        public int SourceSvlan { get; set; }
        public int SourceCvlan { get; set; }
        public string LineStatus { get; set; }
        public string DefaultKit { get; set; }
    }
}
