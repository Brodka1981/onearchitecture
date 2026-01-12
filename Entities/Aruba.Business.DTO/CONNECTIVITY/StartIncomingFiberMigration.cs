using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class StartIncomingFiberMigrationRequest
    {
        public int? MigrationId { get; set; }
        public int? ActivationOrderId { get; set; }
        public bool IsAutomaticRequest { get; set; }
        public string Operator { get; set; }

        public StartIncomingFiberMigrationRequestMigrationData NewMigrationData { get; set; }
    }

    public class StartIncomingFiberMigrationRequestMigrationData
    {
        public string CowCode { get; set; }
        public string CorCode { get; set; }
        public string CosCode { get; set; }
        public List<string> DirectoryNumbers { get; set; }
    }
}