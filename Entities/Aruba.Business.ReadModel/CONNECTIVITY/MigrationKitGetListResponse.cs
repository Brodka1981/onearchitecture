using System;

namespace Aruba.Business.ReadModel
{
    public class MigrationKitGetListResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ProviderId { get; set; }
        public string Description { get; set; }
        public int WorkOrderCreationStatusId { get; set; }
        public string SourceFileName { get; set; }
        public DateTime CreationDate { get; set; }
        public int TotalLines { get; set; }
        public int SummaryToBeMigrated { get; set; }
        public int SummaryInMigration { get; set; }
        public int SummaryMigrated { get; set; }
        public int SummaryInError { get; set; }
    }
}
