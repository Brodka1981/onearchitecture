using System;

namespace Aruba.Business.ReadModel.CONNECTIVITY.MigrationKit
{
    public class MigrationKitMigrationStatusCsvRow
    {
        public int ProviderId { get; set; }
        public string TargetListName { get; set; }
        public int KitMigrationTargetLineId { get; set; }
        public int KitMigrationTargetListId { get; set; }
        public int OrderId { get; set; }
        public int ServiceId { get; set; }
        public int WorkOrderId { get; set; }
        public string Region { get; set; }
        public string Province { get; set; }
        public string Pop { get; set; }
        public string SourceKit { get; set; }
        public int SourceSvlan { get; set; }
        public int SourceCvlan { get; set; }
        public string TargetKit { get; set; }
        public int TargetSvlan { get; set; }
        public int TargetCvlan { get; set; }
        public string CreatedDate { get; set; }
        public string CreatedById { get; set; }
        public string LastModifiedDate { get; set; }
        public string LastModifiedById { get; set; }
        public bool IsDeleted { get; set; }
        public string WorkOrderStatus { get; set; }
        public string LineStatus { get; set; }
        public string Event { get; set; }
        public string EventDate { get; set; }
        public string EventReasonMessage { get; set; }
        public string EventSource { get; set; }
        public int? EventProcessingAttempts { get; set; }
    }
}
