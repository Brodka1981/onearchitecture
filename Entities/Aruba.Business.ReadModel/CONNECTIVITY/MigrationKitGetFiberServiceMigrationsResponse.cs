using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class MigrationKitGetFiberServiceMigrationsResponse
    {
        public List<MigrationKitGetFiberServiceMigrationLine> Lines { get; set; }
    }

    public class MigrationKitGetFiberServiceMigrationLine
    {
        public int LineId { get; set; }
        public int ListId { get; set; }
        public int ServiceId { get; set; }
        public int? WorkOrderId { get; set; }
        public int? WorkOrderStatusId { get; set; }
    }
}
