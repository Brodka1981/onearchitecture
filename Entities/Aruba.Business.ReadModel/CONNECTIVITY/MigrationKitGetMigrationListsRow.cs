using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class MigrationKitGetMigrationListsRow
    {
        public int MigrationKitListId { get; set; }
        public string Name { get; set; }
        public int FiberServiceProviderId { get; set; }
        public string Description { get; set; }
        public int WorkOrdersCreationStatusId { get; set; }
        public string SourceFileName { get; set; }
        public System.DateTime CreatedOnUtc { get; set; }
        public bool IsDeleted { get; set; }
        public Nullable<int> TotalLines { get; set; }
        public Nullable<int> SummaryToBeMigrated { get; set; }
        public Nullable<int> SummaryInMigration { get; set; }
        public Nullable<int> SummaryMigrated { get; set; }
        public Nullable<int> SummaryInError { get; set; }
    }
}
