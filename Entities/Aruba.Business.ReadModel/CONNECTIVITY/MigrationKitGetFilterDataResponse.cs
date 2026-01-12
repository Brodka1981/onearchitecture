using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class MigrationKitGetFilterDataResponse
    {
        public List<MigrationKitProvider> Providers { get; set; }
        public List<MigrationKitServiceStatus> ServiceStatuses { get; set; }
        public List<MigrationKitRegion> Regions { get; set; }
        public List<MigrationKitStatus> MigrationStatuses { get; set; }
    }

    public class MigrationKitProvider
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class MigrationKitServiceStatus
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool VisibleInMigrationLineFilter { get; set; }
    }

    public class MigrationKitRegion
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<MigrationKitProvince> Provinces { get; set; }

    }

    public class MigrationKitProvince
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
    }

    public class MigrationKitStatus
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
